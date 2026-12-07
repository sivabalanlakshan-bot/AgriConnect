using Microsoft.EntityFrameworkCore;
using FarmerService.Entities;



namespace FarmerService.Data
{
    public class FarmerDbContext : DbContext
    {
        public FarmerDbContext(DbContextOptions<FarmerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Farmer> Farmers { get; set; }
        public DbSet<SupplyRequest> SupplyRequests { get; set; } 
        public DbSet<CropListing> CropListings { get; set; }  
        public DbSet<FarmerOrder> FarmerOrders { get; set; } 
    }
}