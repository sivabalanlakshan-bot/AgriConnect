using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AdminService.Data;
using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AdminService.Services;

public class AuthService : IAuthService
{
    private readonly AdminDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AdminDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterAdminDto dto)
    {
        if (await _context.Admins.AnyAsync(a => a.Email == dto.Email))
            return null;

        var admin = new Admin
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _context.Admins.Add(admin);
        await _context.SaveChangesAsync();
        return CreateToken(admin);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == dto.Email);
        if (admin == null || !BCrypt.Net.BCrypt.Verify(dto.Password, admin.PasswordHash))
            return null;

        return CreateToken(admin);
    }

    private AuthResponseDto CreateToken(Admin admin)
    {
        var jwt = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiryMinutes"]!));

        var claims = new[]
        {
            new Claim("id", admin.Id.ToString()),
            new Claim("name", admin.FullName),
            new Claim("email", admin.Email),
            new Claim("role", "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            FullName = admin.FullName,
            Email = admin.Email,
            ExpiresAt = expires
        };
    }
}
