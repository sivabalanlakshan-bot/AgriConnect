namespace AdminService.Models;

public enum UserRole
{
    Farmer,
    Supplier,
    Officer
}

public class ManagedUser
{
    public int Id { get; set; }
    public int ExternalUserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
