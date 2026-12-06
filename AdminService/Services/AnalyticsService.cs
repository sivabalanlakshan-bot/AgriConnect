using AdminService.Data;
using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly AdminDbContext _context;

    public AnalyticsService(AdminDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsSummaryDto> GetSummaryAsync()
    {
        var summary = new AnalyticsSummaryDto();

        // Ella roles-um 0-oda start aagum, apram real counts
        foreach (var role in Enum.GetValues<UserRole>())
            summary.UsersByRole[role.ToString()] = 0;

        var usersByRole = await _context.ManagedUsers
            .GroupBy(u => u.Role)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToListAsync();
        foreach (var item in usersByRole)
            summary.UsersByRole[item.Role.ToString()] = item.Count;

        summary.ActiveUsers = await _context.ManagedUsers.CountAsync(u => u.IsActive);
        summary.InactiveUsers = await _context.ManagedUsers.CountAsync(u => !u.IsActive);

        foreach (var status in Enum.GetValues<TransactionStatus>())
            summary.TransactionsByStatus[status.ToString()] = 0;

        var transactionsByStatus = await _context.Transactions
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();
        foreach (var item in transactionsByStatus)
            summary.TransactionsByStatus[item.Status.ToString()] = item.Count;

        summary.CompletedTransactionValue = await _context.Transactions
            .Where(t => t.Status == TransactionStatus.Completed)
            .SumAsync(t => t.Amount);

        var activityByService = await _context.ActivityLogs
            .GroupBy(a => a.ServiceName)
            .Select(g => new { Service = g.Key, Count = g.Count() })
            .ToListAsync();
        foreach (var item in activityByService)
            summary.ActivityByService[item.Service] = item.Count;

        return summary;
    }
}
