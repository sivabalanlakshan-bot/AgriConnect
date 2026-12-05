using AgriConnect.DTOs;

namespace AgriConnect.IServices;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterOfficerDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}
