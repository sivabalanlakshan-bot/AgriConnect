using AgriConnect.DTOs;

namespace AgriConnect.IServices;

public interface IComplianceService
{
    Task<ComplianceReportResponseDto> CreateAsync(int officerId, CreateComplianceReportDto dto);
    Task<List<ComplianceReportResponseDto>> GetAllAsync();
    Task<ComplianceReportResponseDto?> GetByIdAsync(int id);
    Task<List<ComplianceReportResponseDto>> GetBySupplierAsync(int supplierId);
}
