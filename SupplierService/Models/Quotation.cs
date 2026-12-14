namespace SupplierService.Models;

public enum QuotationStatus
{
    Submitted,
    Accepted,
    Rejected
}

public class Quotation
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int SupplyRequestId { get; set; }
    public SupplyRequest? SupplyRequest { get; set; }
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int DeliveryEstimateDays { get; set; }
    public string? Notes { get; set; }
    public QuotationStatus Status { get; set; } = QuotationStatus.Submitted;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
