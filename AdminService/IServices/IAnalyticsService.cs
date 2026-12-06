using AdminService.DTOs;

namespace AdminService.IServices;

public interface IAnalyticsService
{
    Task<AnalyticsSummaryDto> GetSummaryAsync();
}
