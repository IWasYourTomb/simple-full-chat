namespace ChatApp.Model;


public class Message
{
    public int Id { get; set; }
    public string User { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public int ChatRoomId { get; set; }
    public ChatRoom ChatRoom { get; set; }
}