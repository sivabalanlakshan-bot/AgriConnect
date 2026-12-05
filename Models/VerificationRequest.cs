namespace AgriConnect.Models;

public enum VerificationStatus
{
    Pending,
    Approved,
    Rejected
}

public class VerificationRequest
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public string CropType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public VerificationStatus Status { get; set; } = VerificationStatus.Pending;
    public int? OfficerId { get; set; }
    public Officer? Officer { get; set; }
    public string? Remarks { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
}
