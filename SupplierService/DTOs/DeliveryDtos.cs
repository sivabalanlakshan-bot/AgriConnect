using System.ComponentModel.DataAnnotations;
using SupplierService.Models;

namespace SupplierService.DTOs;

public class UpdateDeliveryStatusDto
{
    [Required] public DeliveryStatus Status { get; set; }
    public string? Notes { get; set; }
}

public class DeliveryResponseDto
{
    public int Id { get; set; }
    public int QuotationId { get; set; }
    public int SupplyRequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
