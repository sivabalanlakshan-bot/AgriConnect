namespace AgriConnect.Models;

public class ComplianceReport
{
    public int Id { get; set; }
    public int OfficerId { get; set; }
    public Officer? Officer { get; set; }
    public int SupplierId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Findings { get; set; } = string.Empty;
    public bool IsCompliant { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
