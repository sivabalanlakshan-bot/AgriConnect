using AgriConnect.Data;
using AgriConnect.DTOs;
using AgriConnect.IServices;
using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Services;

public class RecommendationService : IRecommendationService
{
    private readonly AppDbContext _context;

    public RecommendationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RecommendationResponseDto> CreateAsync(int officerId, CreateRecommendationDto dto)
    {
        var recommendation = new Recommendation
        {
            OfficerId = officerId,
            FarmerId = dto.FarmerId,
            Message = dto.Message
        };

        _context.Recommendations.Add(recommendation);
        await _context.SaveChangesAsync();
        return ToDto(recommendation);
    }

    public async Task<List<RecommendationResponseDto>> GetByOfficerAsync(int officerId)
    {
        var items = await _context.Recommendations
            .Where(r => r.OfficerId == officerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<List<RecommendationResponseDto>> GetByFarmerAsync(int farmerId)
    {
        var items = await _context.Recommendations
            .Where(r => r.FarmerId == farmerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return items.Select(ToDto).ToList();
    }

    private static RecommendationResponseDto ToDto(Recommendation r) => new()
    {
        Id = r.Id,
        OfficerId = r.OfficerId,
        FarmerId = r.FarmerId,
        Message = r.Message,
        CreatedAt = r.CreatedAt
    };
}
