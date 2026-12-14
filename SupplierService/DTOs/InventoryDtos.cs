using System.ComponentModel.DataAnnotations;

namespace SupplierService.DTOs;

public class SaveInventoryItemDto
{
    [Required] public string ItemName { get; set; } = string.Empty;
    [Range(0, int.MaxValue)] public int Quantity { get; set; }
    [Range(0.01, double.MaxValue)] public decimal UnitPrice { get; set; }
}

public class InventoryItemResponseDto
{
    public int Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
