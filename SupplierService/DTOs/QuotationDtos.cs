using System.ComponentModel.DataAnnotations;

namespace SupplierService.DTOs;

public class CreateQuotationDto
{
    [Required] public int SupplyRequestId { get; set; }
    [Range(0.01, double.MaxValue)] public decimal UnitPrice { get; set; }
    [Range(1, int.MaxValue)] public int StockQuantity { get; set; }
    [Range(1, 365)] public int DeliveryEstimateDays { get; set; }
    public string? Notes { get; set; }
}

public class QuotationResponseDto
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int SupplyRequestId { get; set; }
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int DeliveryEstimateDays { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
