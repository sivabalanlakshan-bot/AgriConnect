using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class FarmerOrderService
    {
        private readonly FarmerDbContext _context;

        public FarmerOrderService(FarmerDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task<FarmerOrder> CreateAsync(
            int farmerId,
            CreateFarmerOrderDto dto)
        {
            var farmer = await _context.Farmers.FindAsync(farmerId);

            if (farmer == null)
                throw new ArgumentException("Farmer not found.");

            ValidateOrder(dto);

            var order = new FarmerOrder
            {
                FarmerId = farmerId,
                SupplierId = dto.SupplierId,
                QuotationId = dto.QuotationId,
                ItemName = dto.ItemName.Trim(),
                Quantity = dto.Quantity,
                TotalPrice = dto.TotalPrice,
                Status = "Confirmed",
                OrderDate = DateTime.UtcNow
            };

            _context.FarmerOrders.Add(order);

            await _context.SaveChangesAsync();

            return order;
        }

        // READ
        public async Task<List<FarmerOrder>> GetByFarmerIdAsync(
            int farmerId)
        {
            return await _context.FarmerOrders
                .Where(o => o.FarmerId == farmerId)
                .ToListAsync();
        }

        // VALIDATION
        private static void ValidateOrder(CreateFarmerOrderDto dto)
        {
            if (dto.SupplierId <= 0)
                throw new ArgumentException("Invalid supplier ID.");

            if (dto.QuotationId <= 0)
                throw new ArgumentException("Invalid quotation ID.");

            if (string.IsNullOrWhiteSpace(dto.ItemName))
                throw new ArgumentException("Item name is required.");

            if (dto.Quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            if (dto.TotalPrice <= 0)
                throw new ArgumentException(
                    "Total price must be greater than zero.");
        }
    }
}