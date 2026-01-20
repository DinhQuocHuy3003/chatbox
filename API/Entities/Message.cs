namespace API.Entities
{
    public class Message
    {
        public Guid MessageId { get; set; }
        public Guid UserId { get; set; } 
        public string UserName { get; set; }
        public string? Title { get; set; }
        public string? FileName { get; set; }
        public byte[]? File { get; set; }
        public string? ContentType { get; set; }
        public long? FileSize { get; set; }
        public DateTime CreatedAt { get; set; }
        public MessageType Type { get; set; }
        public User User { get; set; }
    }

    public enum MessageType
    {
        Message,
        Emotion
    }
}
