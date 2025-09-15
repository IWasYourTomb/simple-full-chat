namespace ChatApp.Model;

public class ChatRoom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Message> Messages { get; set; } = new();
}