using AdminService.Models;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Data;

public class AdminDbContext : DbContext
{
    public AdminDbContext(DbContextOptions<AdminDbContext> options) : base(options) { }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<ManagedUser> ManagedUsers => Set<ManagedUser>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>().HasIndex(a => a.Email).IsUnique();

        modelBuilder.Entity<ManagedUser>().Property(u => u.Role).HasConversion<string>();
        modelBuilder.Entity<ManagedUser>().HasIndex(u => new { u.Role, u.ExternalUserId }).IsUnique();

        modelBuilder.Entity<TransactionRecord>().Property(t => t.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<TransactionRecord>().Property(t => t.Status).HasConversion<string>();
    }
}
