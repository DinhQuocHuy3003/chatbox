using API.Entities;
using Firebase.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        public UserController(AppDbContext db, IConfiguration config)
        {
            _config = config;
            _db = db;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new User
            {
                UserId = Guid.NewGuid(),
                UserName = dto.UserName
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromQuery] string mac,[FromQuery] string userName)
        {
            var user = await _db.Users
          .FirstOrDefaultAsync(x => x.MAC == mac && x.UserName == userName);

            if (user == null)
            {
                user = new User
                {
                    MAC = mac,
                    UserName = userName
                };

                _db.Users.Add(user);
                await _db.SaveChangesAsync();
            }

            return Ok(new { user.UserId, user.UserName});
        }

        [HttpPost("image")]
        public async Task<IActionResult> Image(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest();
            string firebaseBucket = _config["Firebase:Bucket"];
            var firebaseStorage = new FirebaseStorage(firebaseBucket);

            string fileName = $"{Guid.NewGuid().ToString()}_{Path.GetFileName(file.FileName)}";
            fileName = fileName.Replace("/", "-");

            var task = firebaseStorage.Child("Pages").Child("image").Child(fileName);
            var stream = file.OpenReadStream();
            await task.PutAsync(stream);
            var url = await task.GetDownloadUrlAsync();

            return Ok(new { imageUrl = url });
        }
        public record RegisterDto(string UserName, string MachineName);
    }
}
