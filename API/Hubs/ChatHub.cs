using API.Entities;
using Microsoft.AspNetCore.SignalR;

namespace API.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _db;

        public ChatHub(AppDbContext db)
        {
            _db = db;
        }

        public async Task SendMessage(string userName, string message)
        {
            // 1️⃣ Lưu DB
            try
            {
                var user = _db.Users.FirstOrDefault(x => x.UserName == userName);
                
                var chat = new Message
                {
                    UserId = user.UserId,
                    UserName = userName,
                    Title = message,
                };

                _db.Messages.Add(chat);
                await _db.SaveChangesAsync();

                await Clients.All.SendAsync(
                    "ReceiveMessage",
                    userName,
                    message
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex); // log server
                throw; // QUAN TRỌNG: ném lại để client thấy
            }
        }
    }
}
