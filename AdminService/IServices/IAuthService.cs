using AdminService.DTOs;

namespace AdminService.IServices;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterAdminDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}
