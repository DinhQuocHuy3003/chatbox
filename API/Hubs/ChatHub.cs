using API.Entities;
using API.Requests;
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

        public async Task SendMessage(ChatPayload payload)
        {
            // 1️⃣ Lưu DB
            try
            {
                var user = _db.Users.FirstOrDefault(x => x.UserName == payload.UserName);
                
                var chat = new Message
                {
                    UserId = user.UserId,
                    UserName = user.UserName,
                    Title = payload.Text,
                };

                _db.Messages.Add(chat);
                await _db.SaveChangesAsync();

                await Clients.All.SendAsync(
                    "ReceiveMessage", payload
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
