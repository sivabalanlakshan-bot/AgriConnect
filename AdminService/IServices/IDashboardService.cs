using AdminService.DTOs;

namespace AdminService.IServices;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync();
}
