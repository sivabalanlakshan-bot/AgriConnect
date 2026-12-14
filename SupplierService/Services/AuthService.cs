using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SupplierService.Data;
using SupplierService.DTOs;
using SupplierService.IServices;
using SupplierService.Models;

namespace SupplierService.Services;

public class AuthService : IAuthService
{
    private readonly SupplierDbContext _context;
    private readonly IConfiguration _config;

    public AuthService(SupplierDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterSupplierDto dto)
    {
        if (await _context.Suppliers.AnyAsync(s => s.Email == dto.Email))
            return null;

        var supplier = new Supplier
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            CompanyName = dto.CompanyName,
            Region = dto.Region
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return CreateToken(supplier);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var supplier = await _context.Suppliers.FirstOrDefaultAsync(s => s.Email == dto.Email);
        if (supplier == null || !BCrypt.Net.BCrypt.Verify(dto.Password, supplier.PasswordHash))
            return null;

        return CreateToken(supplier);
    }

    private AuthResponseDto CreateToken(Supplier supplier)
    {
        var jwt = _config.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiryMinutes"]!));

        var claims = new[]
        {
            new Claim("id", supplier.Id.ToString()),
            new Claim("name", supplier.FullName),
            new Claim("email", supplier.Email),
            new Claim("role", "Supplier")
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
            FullName = supplier.FullName,
            Email = supplier.Email,
            ExpiresAt = expires
        };
    }
}
