namespace ChatApp.Server.Models;

public class Message
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? ReceiverId { get; set; }   // null = group chat, set = DM
    public User? Receiver { get; set; }
}
