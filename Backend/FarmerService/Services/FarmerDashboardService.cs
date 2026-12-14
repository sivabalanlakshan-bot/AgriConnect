using FarmerService.Data;
using FarmerService.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class FarmerDashboardService
    {
        private readonly FarmerDbContext _context;

        public FarmerDashboardService(FarmerDbContext context)
        {
            _context = context;
        }

        public async Task<FarmerDashboardDto?> GetDashboardAsync(int farmerId)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Id == farmerId);

            if (farmer == null)
            {
                return null;
            }

            return new FarmerDashboardDto
            {
                FarmerId = farmer.Id,
                FarmerName = farmer.FullName,

                TotalSupplyRequests = await _context.SupplyRequests
                    .CountAsync(s => s.FarmerId == farmerId),

                TotalCropListings = await _context.CropListings
                    .CountAsync(c => c.FarmerId == farmerId),

                TotalOrders = await _context.FarmerOrders
                    .CountAsync(o => o.FarmerId == farmerId)
            };
        }
    }
}