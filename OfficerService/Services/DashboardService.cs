using AgriConnect.Data;
using AgriConnect.DTOs;
using AgriConnect.IServices;
using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetAsync(int officerId)
    {
        return new DashboardDto
        {
            PendingRequests = await _context.VerificationRequests
                .CountAsync(v => v.Status == VerificationStatus.Pending),
            ApprovedByMe = await _context.VerificationRequests
                .CountAsync(v => v.Status == VerificationStatus.Approved && v.OfficerId == officerId),
            RejectedByMe = await _context.VerificationRequests
                .CountAsync(v => v.Status == VerificationStatus.Rejected && v.OfficerId == officerId),
            MyComplianceReports = await _context.ComplianceReports
                .CountAsync(c => c.OfficerId == officerId),
            MyRecommendations = await _context.Recommendations
                .CountAsync(r => r.OfficerId == officerId)
        };
    }
}
