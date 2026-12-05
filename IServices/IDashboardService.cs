using AgriConnect.DTOs;

namespace AgriConnect.IServices;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(int officerId);
}
