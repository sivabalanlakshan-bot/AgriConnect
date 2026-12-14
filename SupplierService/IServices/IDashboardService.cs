using SupplierService.DTOs;

namespace SupplierService.IServices;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(int supplierId);
}
