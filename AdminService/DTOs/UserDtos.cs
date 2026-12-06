using System.ComponentModel.DataAnnotations;
using AdminService.Models;

namespace AdminService.DTOs;

public class CreateManagedUserDto
{
    [Required] public int ExternalUserId { get; set; }
    [Required] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public UserRole Role { get; set; }
}

public class ManagedUserResponseDto
{
    public int Id { get; set; }
    public int ExternalUserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
