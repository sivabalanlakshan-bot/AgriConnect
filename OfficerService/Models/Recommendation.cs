namespace AgriConnect.Models;

public class Recommendation
{
    public int Id { get; set; }
    public int OfficerId { get; set; }
    public Officer? Officer { get; set; }
    public int FarmerId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
