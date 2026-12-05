using AgriConnect.Data;
using AgriConnect.DTOs;
using AgriConnect.IServices;
using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Services;

public class VerificationService : IVerificationService
{
    private readonly AppDbContext _context;

    public VerificationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<VerificationResponseDto> CreateAsync(CreateVerificationRequestDto dto)
    {
        var request = new VerificationRequest
        {
            SupplyRequestId = dto.SupplyRequestId,
            FarmerId = dto.FarmerId,
            CropType = dto.CropType,
            Quantity = dto.Quantity
        };

        _context.VerificationRequests.Add(request);
        await _context.SaveChangesAsync();
        return ToDto(request);
    }

    public async Task<List<VerificationResponseDto>> GetAllAsync(VerificationStatus? status)
    {
        var query = _context.VerificationRequests.AsQueryable();

        if (status.HasValue)
            query = query.Where(v => v.Status == status.Value);

        var items = await query.OrderByDescending(v => v.SubmittedAt).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<VerificationResponseDto?> GetByIdAsync(int id)
    {
        var request = await _context.VerificationRequests.FindAsync(id);
        return request == null ? null : ToDto(request);
    }

    public async Task<(VerificationResponseDto? Result, string? Error)> ReviewAsync(
        int id, int officerId, VerificationStatus newStatus, string? remarks)
    {
        var request = await _context.VerificationRequests.FindAsync(id);
        if (request == null)
            return (null, "NotFound");

        if (request.Status != VerificationStatus.Pending)
            return (null, "AlreadyReviewed");

        request.Status = newStatus;
        request.OfficerId = officerId;
        request.Remarks = remarks;
        request.ReviewedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return (ToDto(request), null);
    }

    private static VerificationResponseDto ToDto(VerificationRequest v) => new()
    {
        Id = v.Id,
        SupplyRequestId = v.SupplyRequestId,
        FarmerId = v.FarmerId,
        CropType = v.CropType,
        Quantity = v.Quantity,
        Status = v.Status.ToString(),
        OfficerId = v.OfficerId,
        Remarks = v.Remarks,
        SubmittedAt = v.SubmittedAt,
        ReviewedAt = v.ReviewedAt
    };
}
