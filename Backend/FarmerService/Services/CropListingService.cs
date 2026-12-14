using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class CropListingService
    {
        private readonly FarmerDbContext _context;

        public CropListingService(FarmerDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task<CropListing> CreateAsync(
            int farmerId,
            CreateCropListingDto dto)
        {
            var farmer = await _context.Farmers.FindAsync(farmerId);

            if (farmer == null)
                throw new ArgumentException("Farmer not found.");

            ValidateListing(
                dto.CropName,
                dto.Quantity,
                dto.PricePerUnit,
                dto.Location);

            var listing = new CropListing
            {
                FarmerId = farmerId,
                CropName = dto.CropName.Trim(),
                Quantity = dto.Quantity,
                PricePerUnit = dto.PricePerUnit,
                Location = dto.Location.Trim(),
                HarvestDate = dto.HarvestDate,
                CreatedAt = DateTime.UtcNow
            };

            _context.CropListings.Add(listing);

            await _context.SaveChangesAsync();

            return listing;
        }

        // READ
        public async Task<List<CropListing>> GetByFarmerIdAsync(
            int farmerId)
        {
            return await _context.CropListings
                .Where(c => c.FarmerId == farmerId)
                .ToListAsync();
        }

        // UPDATE
        public async Task<CropListing?> UpdateAsync(
            int listingId,
            int farmerId,
            UpdateCropListingDto dto)
        {
            ValidateListing(
                dto.CropName,
                dto.Quantity,
                dto.PricePerUnit,
                dto.Location);

            var listing = await _context.CropListings
                .FirstOrDefaultAsync(x =>
                    x.Id == listingId &&
                    x.FarmerId == farmerId);

            if (listing == null)
                return null;

            listing.CropName = dto.CropName.Trim();
            listing.Quantity = dto.Quantity;
            listing.PricePerUnit = dto.PricePerUnit;
            listing.Location = dto.Location.Trim();
            listing.HarvestDate = dto.HarvestDate;

            await _context.SaveChangesAsync();

            return listing;
        }

        // DELETE
        public async Task<bool> DeleteAsync(
            int listingId,
            int farmerId)
        {
            var listing = await _context.CropListings
                .FirstOrDefaultAsync(x =>
                    x.Id == listingId &&
                    x.FarmerId == farmerId);

            if (listing == null)
                return false;

            _context.CropListings.Remove(listing);

            await _context.SaveChangesAsync();

            return true;
        }

        // VALIDATION
        private static void ValidateListing(
            string cropName,
            decimal quantity,
            decimal pricePerUnit,
            string location)
        {
            if (string.IsNullOrWhiteSpace(cropName))
                throw new ArgumentException("Crop name is required.");

            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            if (pricePerUnit <= 0)
                throw new ArgumentException(
                    "Price must be greater than zero.");

            if (string.IsNullOrWhiteSpace(location))
                throw new ArgumentException(
                    "Location is required.");
        }
    }
}