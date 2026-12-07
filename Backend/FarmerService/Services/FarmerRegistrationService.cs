
using FarmerService.Data;
using FarmerService.DTOs;
using FarmerService.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FarmerService.Services
{
    public class FarmerRegistrationService
    {
        private readonly FarmerDbContext _context;
        private readonly PasswordHasher<Farmer> _passwordHasher;

        public FarmerRegistrationService(FarmerDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Farmer>();
        }

        public async Task<Farmer> RegisterAsync(FarmerRegisterDto dto)
        {
            var existingFarmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Email == dto.Email);

            if (existingFarmer != null)
            {
                throw new Exception("Email already registered.");
            }

            var farmer = new Farmer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            };

            farmer.PasswordHash =
                _passwordHasher.HashPassword(farmer, dto.Password);

            _context.Farmers.Add(farmer);

            await _context.SaveChangesAsync();

            return farmer;
        }

        public async Task<Farmer?> LoginAsync(FarmerLoginDto dto)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Email == dto.Email);

            if (farmer == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                farmer,
                farmer.PasswordHash,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return farmer;
        }

        public async Task<FarmerProfileDto?> GetProfileAsync(int farmerId)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Id == farmerId);

            if (farmer == null)
                return null;

            return new FarmerProfileDto
            {
                Id = farmer.Id,
                FullName = farmer.FullName,
                Email = farmer.Email,
                PhoneNumber = farmer.PhoneNumber,
                Address = farmer.Address,
                CreatedAt = farmer.CreatedAt
            };
        }

        public async Task<FarmerProfileDto?> UpdateProfileAsync(
            int farmerId,
            UpdateFarmerProfileDto dto)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Id == farmerId);

            if (farmer == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.FullName))
                throw new ArgumentException("Full name is required.");

            farmer.FullName = dto.FullName;
            farmer.PhoneNumber = dto.PhoneNumber;
            farmer.Address = dto.Address;

            await _context.SaveChangesAsync();

            return await GetProfileAsync(farmerId);
        }
    }
}
