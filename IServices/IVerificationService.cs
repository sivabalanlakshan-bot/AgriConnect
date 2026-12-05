using AgriConnect.DTOs;
using AgriConnect.Models;

namespace AgriConnect.IServices;

public interface IVerificationService
{
    Task<VerificationResponseDto> CreateAsync(CreateVerificationRequestDto dto);
    Task<List<VerificationResponseDto>> GetAllAsync(VerificationStatus? status);
    Task<VerificationResponseDto?> GetByIdAsync(int id);
    Task<(VerificationResponseDto? Result, string? Error)> ReviewAsync(
        int id, int officerId, VerificationStatus newStatus, string? remarks);
}
