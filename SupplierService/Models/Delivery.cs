namespace SupplierService.Models;

public enum DeliveryStatus
{
    Pending,
    Dispatched,
    Delivered
}

public class Delivery
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int QuotationId { get; set; }
    public Quotation? Quotation { get; set; }
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Pending;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
