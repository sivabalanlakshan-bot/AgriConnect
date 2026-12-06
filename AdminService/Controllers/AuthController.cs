using AdminService.DTOs;
using AdminService.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // Ippo test-ku open. Real system-la first admin-ku mattum / seed data-va maathanum.
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterAdminDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (result == null)
            return Conflict(new { message = "Email already registered" });
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result == null)
            return Unauthorized(new { message = "Invalid email or password" });
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            Id = User.FindFirst("id")?.Value,
            Name = User.FindFirst("name")?.Value,
            Email = User.FindFirst("email")?.Value
        });
    }
}
