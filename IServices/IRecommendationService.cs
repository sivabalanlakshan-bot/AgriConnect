using AgriConnect.DTOs;

namespace AgriConnect.IServices;

public interface IRecommendationService
{
    Task<RecommendationResponseDto> CreateAsync(int officerId, CreateRecommendationDto dto);
    Task<List<RecommendationResponseDto>> GetByOfficerAsync(int officerId);
    Task<List<RecommendationResponseDto>> GetByFarmerAsync(int farmerId);
}
