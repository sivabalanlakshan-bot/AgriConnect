using AdminService.Data;
using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services;

public class DashboardService : IDashboardService
{
    private readonly AdminDbContext _context;

    public DashboardService(AdminDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetAsync()
    {
        var since = DateTime.UtcNow.AddDays(-7);

        var recent = await _context.ActivityLogs
            .OrderByDescending(a => a.CreatedAt)
            .Take(5)
            .ToListAsync();

        return new DashboardDto
        {
            TotalUsers = await _context.ManagedUsers.CountAsync(),
            ActiveUsers = await _context.ManagedUsers.CountAsync(u => u.IsActive),
            TotalTransactions = await _context.Transactions.CountAsync(),
            CompletedTransactionValue = await _context.Transactions
                .Where(t => t.Status == TransactionStatus.Completed)
                .SumAsync(t => t.Amount),
            ActivityLast7Days = await _context.ActivityLogs.CountAsync(a => a.CreatedAt >= since),
            RecentActivities = recent.Select(a => new ActivityLogResponseDto
            {
                Id = a.Id,
                ServiceName = a.ServiceName,
                Action = a.Action,
                PerformedBy = a.PerformedBy,
                Details = a.Details,
                CreatedAt = a.CreatedAt
            }).ToList()
        };
    }
}
