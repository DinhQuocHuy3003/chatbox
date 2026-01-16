namespace API.Entities
{
    public class User
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string MAC { get; set; }
        public DateTime FirstSeen { get; set; }
        public List<Message>? Messages { get; set; }
    }
}
