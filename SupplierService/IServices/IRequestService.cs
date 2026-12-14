using SupplierService.DTOs;
using SupplierService.Models;

namespace SupplierService.IServices;

public interface IRequestService
{
    Task<(SupplyRequestResponseDto? Result, string? Error)> CreateAsync(CreateSupplyRequestDto dto);
    Task<List<SupplyRequestResponseDto>> GetAllAsync(RequestStatus? status);
}
