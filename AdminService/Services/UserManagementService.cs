using AdminService.Data;
using AdminService.DTOs;
using AdminService.IServices;
using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Services;

public class UserManagementService : IUserManagementService
{
    private readonly AdminDbContext _context;

    public UserManagementService(AdminDbContext context)
    {
        _context = context;
    }

    public async Task<(ManagedUserResponseDto? Result, string? Error)> CreateAsync(
        CreateManagedUserDto dto, string performedBy)
    {
        var exists = await _context.ManagedUsers
            .AnyAsync(u => u.Role == dto.Role && u.ExternalUserId == dto.ExternalUserId);
        if (exists)
            return (null, "AlreadyExists");

        var user = new ManagedUser
        {
            ExternalUserId = dto.ExternalUserId,
            FullName = dto.FullName,
            Email = dto.Email,
            Role = dto.Role
        };

        _context.ManagedUsers.Add(user);
        _context.ActivityLogs.Add(new ActivityLog
        {
            ServiceName = "AdminService",
            Action = "User registered",
            PerformedBy = performedBy,
            Details = $"{user.FullName} ({user.Role})"
        });

        await _context.SaveChangesAsync();
        return (ToDto(user), null);
    }

    public async Task<List<ManagedUserResponseDto>> GetAllAsync(UserRole? role, bool? isActive)
    {
        var query = _context.ManagedUsers.AsQueryable();

        if (role.HasValue)
            query = query.Where(u => u.Role == role.Value);
        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        var items = await query.OrderBy(u => u.FullName).ToListAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<ManagedUserResponseDto?> GetByIdAsync(int id)
    {
        var user = await _context.ManagedUsers.FindAsync(id);
        return user == null ? null : ToDto(user);
    }

    public async Task<ManagedUserResponseDto?> SetActiveAsync(int id, bool isActive, string performedBy)
    {
        var user = await _context.ManagedUsers.FindAsync(id);
        if (user == null)
            return null;

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;

        _context.ActivityLogs.Add(new ActivityLog
        {
            ServiceName = "AdminService",
            Action = isActive ? "User activated" : "User deactivated",
            PerformedBy = performedBy,
            Details = $"{user.FullName} ({user.Role})"
        });

        await _context.SaveChangesAsync();
        return ToDto(user);
    }

    private static ManagedUserResponseDto ToDto(ManagedUser u) => new()
    {
        Id = u.Id,
        ExternalUserId = u.ExternalUserId,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role.ToString(),
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt,
        UpdatedAt = u.UpdatedAt
    };
}
