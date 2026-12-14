using SupplierService.DTOs;

namespace SupplierService.IServices;

public interface IQuotationService
{
    Task<(QuotationResponseDto? Result, string? Error)> CreateAsync(int supplierId, CreateQuotationDto dto);
    Task<List<QuotationResponseDto>> GetMineAsync(int supplierId);
    Task<(QuotationResponseDto? Result, string? Error)> AcceptAsync(int id);
}
