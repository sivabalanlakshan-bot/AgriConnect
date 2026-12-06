using AdminService.DTOs;
using AdminService.Models;

namespace AdminService.IServices;

public interface IUserManagementService
{
    Task<(ManagedUserResponseDto? Result, string? Error)> CreateAsync(CreateManagedUserDto dto, string performedBy);
    Task<List<ManagedUserResponseDto>> GetAllAsync(UserRole? role, bool? isActive);
    Task<ManagedUserResponseDto?> GetByIdAsync(int id);
    Task<ManagedUserResponseDto?> SetActiveAsync(int id, bool isActive, string performedBy);
}
