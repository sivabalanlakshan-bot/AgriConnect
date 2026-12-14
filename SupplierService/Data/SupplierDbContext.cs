using Microsoft.EntityFrameworkCore;
using SupplierService.Models;

namespace SupplierService.Data;

public class SupplierDbContext : DbContext
{
    public SupplierDbContext(DbContextOptions<SupplierDbContext> options) : base(options) { }

    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<SupplyRequest> SupplyRequests => Set<SupplyRequest>();
    public DbSet<Quotation> Quotations => Set<Quotation>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>().HasIndex(s => s.Email).IsUnique();

        modelBuilder.Entity<InventoryItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);

        modelBuilder.Entity<SupplyRequest>().HasIndex(r => r.ExternalRequestId).IsUnique();
        modelBuilder.Entity<SupplyRequest>().Property(r => r.Status).HasConversion<string>();

        modelBuilder.Entity<Quotation>().Property(q => q.UnitPrice).HasPrecision(18, 2);
        modelBuilder.Entity<Quotation>().Property(q => q.Status).HasConversion<string>();
        modelBuilder.Entity<Quotation>().HasIndex(q => new { q.SupplierId, q.SupplyRequestId }).IsUnique();

        modelBuilder.Entity<Delivery>().Property(d => d.Status).HasConversion<string>();
    }
}
