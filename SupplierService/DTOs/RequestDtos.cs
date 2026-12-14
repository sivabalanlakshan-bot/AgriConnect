using System.ComponentModel.DataAnnotations;

namespace SupplierService.DTOs;

public class CreateSupplyRequestDto
{
    [Required] public int ExternalRequestId { get; set; }
    [Required] public int FarmerId { get; set; }
    [Required] public string ItemName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Required] public string DeliveryLocation { get; set; } = string.Empty;
    [Required] public DateTime PreferredDate { get; set; }
}

public class SupplyRequestResponseDto
{
    public int Id { get; set; }
    public int ExternalRequestId { get; set; }
    public int FarmerId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
