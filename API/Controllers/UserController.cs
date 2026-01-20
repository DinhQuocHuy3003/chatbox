using API.Entities;
using API.Hubs;
using Firebase.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly IHubContext<ChatHub> _hub;

        public UserController(IWebHostEnvironment env, AppDbContext db, IConfiguration config, IHubContext<ChatHub> hub)
        {
            _env = env;
            _db = db;
            _config = config;
            _hub = hub;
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

        [HttpPost("upload")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> Upload(IFormFile file, string userName)
        {
            if (file == null || file.Length == 0)
                return BadRequest();

            var dir = Path.Combine("wwwroot", "files");
            Directory.CreateDirectory(dir);

            var fileId = Guid.NewGuid().ToString();
            var fileName = $"{fileId}_{file.FileName}";
            var path = Path.Combine(dir, fileName);

            await using var fs = new FileStream(
                path,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 1024 * 1024,
                useAsync: true
            );

            await file.CopyToAsync(fs);

            var downloadUrl =
                $"http://{Request.Host}/api/User/download/{Uri.EscapeDataString(fileName)}";
            // 🔔 báo cho client
            await _hub.Clients.All.SendAsync("ReceiveMessage", new
            {
                UserName = userName,
                Text = downloadUrl
            });

            return Ok();
        }

        [HttpGet("download/{fileName}")]
        public IActionResult Download(string fileName)
        {
            var filePath = Path.Combine(
                        _env.WebRootPath, // 👉 C:\...\wwwroot
                        "files",
                        fileName
                         );  

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/octet-stream";
            return PhysicalFile(filePath, contentType, fileName, enableRangeProcessing: true);
        }


        [HttpGet("download-db/{id}")]
        public async Task<IActionResult> DownloadDb(Guid id)
        {
            var msg = await _db.Messages.FindAsync(id);
            if (msg == null) return NotFound();

            return File(msg.File, msg.ContentType, msg.FileName);
        }


        public record RegisterDto(string UserName, string MachineName);
    }
}
