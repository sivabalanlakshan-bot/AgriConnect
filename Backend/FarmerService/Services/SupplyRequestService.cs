using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class SupplyRequestService
    {
        private readonly FarmerDbContext _context;

        public SupplyRequestService(FarmerDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task<SupplyRequest> CreateAsync(
            int farmerId,
            CreateSupplyRequestDto dto)
        {
            var farmer = await _context.Farmers.FindAsync(farmerId);

            if (farmer == null)
                throw new ArgumentException("Farmer not found.");

            ValidateRequest(
                dto.ItemName,
                dto.Quantity,
                dto.DeliveryLocation);

            var request = new SupplyRequest
            {
                FarmerId = farmerId,
                ItemName = dto.ItemName.Trim(),
                Quantity = dto.Quantity,
                DeliveryLocation = dto.DeliveryLocation.Trim(),
                PreferredDate = dto.PreferredDate,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.SupplyRequests.Add(request);

            await _context.SaveChangesAsync();

            return request;
        }

        // READ
        public async Task<List<SupplyRequest>> GetByFarmerIdAsync(
            int farmerId)
        {
            return await _context.SupplyRequests
                .Where(s => s.FarmerId == farmerId)
                .ToListAsync();
        }

        // UPDATE
        public async Task<SupplyRequest?> UpdateAsync(
            int requestId,
            int farmerId,
            UpdateSupplyRequestDto dto)
        {
            ValidateRequest(
                dto.ItemName,
                dto.Quantity,
                dto.DeliveryLocation);

            var request = await _context.SupplyRequests
                .FirstOrDefaultAsync(s =>
                    s.Id == requestId &&
                    s.FarmerId == farmerId);

            if (request == null)
                return null;

            request.ItemName = dto.ItemName.Trim();
            request.Quantity = dto.Quantity;
            request.DeliveryLocation = dto.DeliveryLocation.Trim();
            request.PreferredDate = dto.PreferredDate;

            await _context.SaveChangesAsync();

            return request;
        }

        // DELETE
        public async Task<bool> DeleteAsync(
            int requestId,
            int farmerId)
        {
            var request = await _context.SupplyRequests
                .FirstOrDefaultAsync(s =>
                    s.Id == requestId &&
                    s.FarmerId == farmerId);

            if (request == null)
                return false;

            _context.SupplyRequests.Remove(request);

            await _context.SaveChangesAsync();

            return true;
        }

        // VALIDATION
        private static void ValidateRequest(
            string itemName,
            decimal quantity,
            string deliveryLocation)
        {
            if (string.IsNullOrWhiteSpace(itemName))
                throw new ArgumentException("Item name is required.");

            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            if (string.IsNullOrWhiteSpace(deliveryLocation))
                throw new ArgumentException(
                    "Delivery location is required.");
        }
    }
}