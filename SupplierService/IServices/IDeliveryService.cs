using SupplierService.DTOs;
using SupplierService.Models;

namespace SupplierService.IServices;

public interface IDeliveryService
{
    Task<List<DeliveryResponseDto>> GetMineAsync(int supplierId);
    Task<(DeliveryResponseDto? Result, string? Error)> UpdateStatusAsync(
        int supplierId, int id, DeliveryStatus newStatus, string? notes);
}
