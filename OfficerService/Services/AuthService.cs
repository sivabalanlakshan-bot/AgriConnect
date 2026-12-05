using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AgriConnect.Data;
using AgriConnect.DTOs;
using AgriConnect.IServices;
using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace AgriConnect.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterOfficerDto dto)
    {
        if (await _context.Officers.AnyAsync(o => o.Email == dto.Email))
            return null;

        var officer = new Officer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Region = dto.Region
        };

        _context.Officers.Add(officer);
        await _context.SaveChangesAsync();
        return CreateToken(officer);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var officer = await _context.Officers.FirstOrDefaultAsync(o => o.Email == dto.Email);
        if (officer == null || !BCrypt.Net.BCrypt.Verify(dto.Password, officer.PasswordHash))
            return null;

        return CreateToken(officer);
    }

    private AuthResponseDto CreateToken(Officer officer)
    {
        var jwt = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiryMinutes"]!));

        var claims = new[]
        {
            new Claim("id", officer.Id.ToString()),
            new Claim("name", officer.FullName),
            new Claim("email", officer.Email),
            new Claim("role", "Officer")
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
            FullName = officer.FullName,
            Email = officer.Email,
            ExpiresAt = expires
        };
    }
}
