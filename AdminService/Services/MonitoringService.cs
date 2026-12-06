using AdminService.Data;
using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services;

public class MonitoringService : IMonitoringService
{
    private readonly AdminDbContext _context;

    public MonitoringService(AdminDbContext context)
    {
        _context = context;
    }

    public async Task<ActivityLogResponseDto> LogActivityAsync(CreateActivityLogDto dto)
    {
        var log = new ActivityLog
        {
            ServiceName = dto.ServiceName,
            Action = dto.Action,
            PerformedBy = dto.PerformedBy,
            Details = dto.Details
        };

        _context.ActivityLogs.Add(log);
        await _context.SaveChangesAsync();
        return ToDto(log);
    }

    public async Task<List<ActivityLogResponseDto>> GetActivitiesAsync(string? serviceName, int limit)
    {
        var query = _context.ActivityLogs.AsQueryable();

        if (!string.IsNullOrWhiteSpace(serviceName))
            query = query.Where(a => a.ServiceName == serviceName);

        var take = Math.Clamp(limit, 1, 200);
        var items = await query.OrderByDescending(a => a.CreatedAt).Take(take).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<TransactionResponseDto> RecordTransactionAsync(CreateTransactionDto dto)
    {
        var transaction = new TransactionRecord
        {
            SupplyRequestId = dto.SupplyRequestId,
            FarmerId = dto.FarmerId,
            SupplierId = dto.SupplierId,
            Amount = dto.Amount
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return ToDto(transaction);
    }

    public async Task<List<TransactionResponseDto>> GetTransactionsAsync(TransactionStatus? status)
    {
        var query = _context.Transactions.AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        var items = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<TransactionResponseDto?> UpdateTransactionStatusAsync(int id, TransactionStatus status)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction == null)
            return null;

        transaction.Status = status;
        transaction.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return ToDto(transaction);
    }

    private static ActivityLogResponseDto ToDto(ActivityLog a) => new()
    {
        Id = a.Id,
        ServiceName = a.ServiceName,
        Action = a.Action,
        PerformedBy = a.PerformedBy,
        Details = a.Details,
        CreatedAt = a.CreatedAt
    };

    private static TransactionResponseDto ToDto(TransactionRecord t) => new()
    {
        Id = t.Id,
        SupplyRequestId = t.SupplyRequestId,
        FarmerId = t.FarmerId,
        SupplierId = t.SupplierId,
        Amount = t.Amount,
        Status = t.Status.ToString(),
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
}
