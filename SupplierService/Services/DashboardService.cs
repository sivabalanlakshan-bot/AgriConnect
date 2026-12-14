using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Services;

public class DashboardService : IDashboardService
{
    private const int LowStockLimit = 10;
    private readonly SupplierDbContext _context;

    public DashboardService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetAsync(int supplierId)
    {
        return new DashboardDto
        {
            OpenRequests = await _context.SupplyRequests
                .CountAsync(r => r.Status == RequestStatus.Open),
            QuotationsSubmitted = await _context.Quotations
                .CountAsync(q => q.SupplierId == supplierId && q.Status == QuotationStatus.Submitted),
            QuotationsAccepted = await _context.Quotations
                .CountAsync(q => q.SupplierId == supplierId && q.Status == QuotationStatus.Accepted),
            DeliveriesPending = await _context.Deliveries
                .CountAsync(d => d.SupplierId == supplierId && d.Status == DeliveryStatus.Pending),
            DeliveriesDispatched = await _context.Deliveries
                .CountAsync(d => d.SupplierId == supplierId && d.Status == DeliveryStatus.Dispatched),
            DeliveriesDelivered = await _context.Deliveries
                .CountAsync(d => d.SupplierId == supplierId && d.Status == DeliveryStatus.Delivered),
            InventoryItems = await _context.InventoryItems
                .CountAsync(i => i.SupplierId == supplierId),
            LowStockItems = await _context.InventoryItems
                .CountAsync(i => i.SupplierId == supplierId && i.Quantity < LowStockLimit)
        };
    }
}
