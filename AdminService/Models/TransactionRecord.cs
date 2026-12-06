namespace AdminService.Models;

public enum TransactionStatus
{
    Pending,
    Completed,
    Cancelled
}

public class TransactionRecord
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public int SupplierId { get; set; }
    public decimal Amount { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
