using AgriConnect.Models;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Officer> Officers => Set<Officer>();
    public DbSet<VerificationRequest> VerificationRequests => Set<VerificationRequest>();
    public DbSet<ComplianceReport> ComplianceReports => Set<ComplianceReport>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Officer>().HasIndex(o => o.Email).IsUnique();
        modelBuilder.Entity<VerificationRequest>().Property(v => v.Quantity).HasPrecision(18, 2);
        modelBuilder.Entity<VerificationRequest>().Property(v => v.Status).HasConversion<string>();
    }
}
