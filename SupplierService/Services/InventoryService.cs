using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Services;

public class InventoryService : IInventoryService
{
    private readonly SupplierDbContext _context;

    public InventoryService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<InventoryItemResponseDto> CreateAsync(int supplierId, SaveInventoryItemDto dto)
    {
        var item = new InventoryItem
        {
            SupplierId = supplierId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice
        };

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<List<InventoryItemResponseDto>> GetAllAsync(int supplierId)
    {
        var items = await _context.InventoryItems
            .Where(i => i.SupplierId == supplierId)
            .OrderBy(i => i.ItemName)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<InventoryItemResponseDto?> GetByIdAsync(int supplierId, int id)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(i => i.Id == id && i.SupplierId == supplierId);
        return item == null ? null : ToDto(item);
    }

    public async Task<InventoryItemResponseDto?> UpdateAsync(int supplierId, int id, SaveInventoryItemDto dto)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(i => i.Id == id && i.SupplierId == supplierId);
        if (item == null)
            return null;

        item.ItemName = dto.ItemName;
        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<bool> DeleteAsync(int supplierId, int id)
    {
        var item = await _context.InventoryItems
            .FirstOrDefaultAsync(i => i.Id == id && i.SupplierId == supplierId);
        if (item == null)
            return false;

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    private static InventoryItemResponseDto ToDto(InventoryItem i) => new()
    {
        Id = i.Id,
        ItemName = i.ItemName,
        Quantity = i.Quantity,
        UnitPrice = i.UnitPrice,
        CreatedAt = i.CreatedAt,
        UpdatedAt = i.UpdatedAt
    };
}
