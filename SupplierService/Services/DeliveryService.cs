using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Services;

public class DeliveryService : IDeliveryService
{
    private readonly SupplierDbContext _context;

    public DeliveryService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<List<DeliveryResponseDto>> GetMineAsync(int supplierId)
    {
        var items = await _context.Deliveries
            .Include(d => d.Quotation)
            .Where(d => d.SupplierId == supplierId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<(DeliveryResponseDto? Result, string? Error)> UpdateStatusAsync(
        int supplierId, int id, DeliveryStatus newStatus, string? notes)
    {
        var delivery = await _context.Deliveries
            .Include(d => d.Quotation)
            .FirstOrDefaultAsync(d => d.Id == id && d.SupplierId == supplierId);
        if (delivery == null)
            return (null, "NotFound");

        if ((int)newStatus <= (int)delivery.Status)
            return (null, "InvalidStatus");

        delivery.Status = newStatus;
        delivery.Notes = notes ?? delivery.Notes;
        delivery.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (ToDto(delivery), null);
    }

    private static DeliveryResponseDto ToDto(Delivery d) => new()
    {
        Id = d.Id,
        QuotationId = d.QuotationId,
        SupplyRequestId = d.Quotation?.SupplyRequestId ?? 0,
        Status = d.Status.ToString(),
        Notes = d.Notes,
        CreatedAt = d.CreatedAt,
        UpdatedAt = d.UpdatedAt
    };
}
