using Microsoft.EntityFrameworkCore;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Services;

public class RequestService : IRequestService
{
    private readonly SupplierDbContext _context;

    public RequestService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<(SupplyRequestResponseDto? Result, string? Error)> CreateAsync(CreateSupplyRequestDto dto)
    {
        if (await _context.SupplyRequests.AnyAsync(r => r.ExternalRequestId == dto.ExternalRequestId))
            return (null, "AlreadyExists");

        var request = new SupplyRequest
        {
            ExternalRequestId = dto.ExternalRequestId,
            FarmerId = dto.FarmerId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            DeliveryLocation = dto.DeliveryLocation,
            PreferredDate = dto.PreferredDate
        };

        _context.SupplyRequests.Add(request);
        await _context.SaveChangesAsync();
        return (ToDto(request), null);
    }

    public async Task<List<SupplyRequestResponseDto>> GetAllAsync(RequestStatus? status)
    {
        var query = _context.SupplyRequests.AsQueryable();

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        var items = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    private static SupplyRequestResponseDto ToDto(SupplyRequest r) => new()
    {
        Id = r.Id,
        ExternalRequestId = r.ExternalRequestId,
        FarmerId = r.FarmerId,
        ItemName = r.ItemName,
        Quantity = r.Quantity,
        DeliveryLocation = r.DeliveryLocation,
        PreferredDate = r.PreferredDate,
        Status = r.Status.ToString(),
        CreatedAt = r.CreatedAt
    };
}
