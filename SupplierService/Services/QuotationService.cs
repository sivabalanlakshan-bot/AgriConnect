using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Services;

public class QuotationService : IQuotationService
{
    private readonly SupplierDbContext _context;

    public QuotationService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<(QuotationResponseDto? Result, string? Error)> CreateAsync(
        int supplierId, CreateQuotationDto dto)
    {
        var request = await _context.SupplyRequests.FindAsync(dto.SupplyRequestId);
        if (request == null)
            return (null, "RequestNotFound");

        if (request.Status != RequestStatus.Open)
            return (null, "RequestClosed");

        var alreadyQuoted = await _context.Quotations
            .AnyAsync(q => q.SupplierId == supplierId && q.SupplyRequestId == dto.SupplyRequestId);
        if (alreadyQuoted)
            return (null, "AlreadyQuoted");

        var quotation = new Quotation
        {
            SupplierId = supplierId,
            SupplyRequestId = dto.SupplyRequestId,
            UnitPrice = dto.UnitPrice,
            StockQuantity = dto.StockQuantity,
            DeliveryEstimateDays = dto.DeliveryEstimateDays,
            Notes = dto.Notes
        };

        _context.Quotations.Add(quotation);
        await _context.SaveChangesAsync();
        return (ToDto(quotation), null);
    }

    public async Task<List<QuotationResponseDto>> GetMineAsync(int supplierId)
    {
        var items = await _context.Quotations
            .Where(q => q.SupplierId == supplierId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<(QuotationResponseDto? Result, string? Error)> AcceptAsync(int id)
    {
        var quotation = await _context.Quotations.FindAsync(id);
        if (quotation == null)
            return (null, "NotFound");

        if (quotation.Status != QuotationStatus.Submitted)
            return (null, "NotSubmitted");

        quotation.Status = QuotationStatus.Accepted;

        var others = await _context.Quotations
            .Where(q => q.SupplyRequestId == quotation.SupplyRequestId
                        && q.Id != quotation.Id
                        && q.Status == QuotationStatus.Submitted)
            .ToListAsync();
        foreach (var other in others)
            other.Status = QuotationStatus.Rejected;

        var request = await _context.SupplyRequests.FindAsync(quotation.SupplyRequestId);
        if (request != null)
            request.Status = RequestStatus.Closed;

        _context.Deliveries.Add(new Delivery
        {
            SupplierId = quotation.SupplierId,
            Quotation = quotation
        });

        await _context.SaveChangesAsync();
        return (ToDto(quotation), null);
    }

    private static QuotationResponseDto ToDto(Quotation q) => new()
    {
        Id = q.Id,
        SupplierId = q.SupplierId,
        SupplyRequestId = q.SupplyRequestId,
        UnitPrice = q.UnitPrice,
        StockQuantity = q.StockQuantity,
        DeliveryEstimateDays = q.DeliveryEstimateDays,
        Notes = q.Notes,
        Status = q.Status.ToString(),
        CreatedAt = q.CreatedAt
    };
}
