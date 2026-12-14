using SupplierService.DTOs;

namespace SupplierService.IServices;

public interface IInventoryService
{
    Task<InventoryItemResponseDto> CreateAsync(int supplierId, SaveInventoryItemDto dto);
    Task<List<InventoryItemResponseDto>> GetAllAsync(int supplierId);
    Task<InventoryItemResponseDto?> GetByIdAsync(int supplierId, int id);
    Task<InventoryItemResponseDto?> UpdateAsync(int supplierId, int id, SaveInventoryItemDto dto);
    Task<bool> DeleteAsync(int supplierId, int id);
}
