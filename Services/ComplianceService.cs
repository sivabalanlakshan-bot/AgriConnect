using AgriConnect.Data;
using AgriConnect.DTOs;
using AgriConnect.IServices;
using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Services;

public class ComplianceService : IComplianceService
{
    private readonly AppDbContext _context;

    public ComplianceService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ComplianceReportResponseDto> CreateAsync(int officerId, CreateComplianceReportDto dto)
    {
        var report = new ComplianceReport
        {
            OfficerId = officerId,
            SupplierId = dto.SupplierId,
            Title = dto.Title,
            Findings = dto.Findings,
            IsCompliant = dto.IsCompliant
        };

        _context.ComplianceReports.Add(report);
        await _context.SaveChangesAsync();
        return ToDto(report);
    }

    public async Task<List<ComplianceReportResponseDto>> GetAllAsync()
    {
        var items = await _context.ComplianceReports
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<ComplianceReportResponseDto?> GetByIdAsync(int id)
    {
        var report = await _context.ComplianceReports.FindAsync(id);
        return report == null ? null : ToDto(report);
    }

    public async Task<List<ComplianceReportResponseDto>> GetBySupplierAsync(int supplierId)
    {
        var items = await _context.ComplianceReports
            .Where(c => c.SupplierId == supplierId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    private static ComplianceReportResponseDto ToDto(ComplianceReport c) => new()
    {
        Id = c.Id,
        OfficerId = c.OfficerId,
        SupplierId = c.SupplierId,
        Title = c.Title,
        Findings = c.Findings,
        IsCompliant = c.IsCompliant,
        CreatedAt = c.CreatedAt
    };
}
