using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class UserAddressRepo : IUserAddress
    {
        private readonly MarketPlaceDbContext _context;

        public UserAddressRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<UserAddressDto>>> GetUserAddresses(string userId)
        {
            var addresses = await _context.TbUserAddresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .Select(a => new UserAddressDto
                {
                    Id = a.Id,
                    Label = a.Label,
                    FullName = a.FullName,
                    PhoneNumber = a.PhoneNumber,
                    AddressLine = a.AddressLine,
                    City = a.City,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country,
                    IsDefault = a.IsDefault,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();

            return ApiResponse<List<UserAddressDto>>.SuccessResponse(addresses);
        }

        public async Task<ApiResponse<UserAddressDto>> GetAddressById(string userId, int addressId)
        {
            var address = await _context.TbUserAddresses
                .Where(a => a.Id == addressId && a.UserId == userId)
                .Select(a => new UserAddressDto
                {
                    Id = a.Id,
                    Label = a.Label,
                    FullName = a.FullName,
                    PhoneNumber = a.PhoneNumber,
                    AddressLine = a.AddressLine,
                    City = a.City,
                    State = a.State,
                    PostalCode = a.PostalCode,
                    Country = a.Country,
                    IsDefault = a.IsDefault,
                    CreatedAt = a.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (address == null)
                return ApiResponse<UserAddressDto>.FailureResponse("العنوان غير موجود");

            return ApiResponse<UserAddressDto>.SuccessResponse(address);
        }

        public async Task<ApiResponse<UserAddressDto>> CreateAddress(string userId, CreateAddressDto dto)
        {
            try
            {
                
            // If this is set as default, remove default from other addresses
            if (dto.IsDefault)
            {
                var existingAddresses = await _context.TbUserAddresses
                    .Where(a => a.UserId == userId && a.IsDefault)
                    .ToListAsync();

                foreach (var addr in existingAddresses)
                {
                    addr.IsDefault = false;
                }
            }
            // If no addresses exist, make this one default
            else
            {
                var hasAddresses = await _context.TbUserAddresses
                    .AnyAsync(a => a.UserId == userId);

                if (!hasAddresses)
                {
                    dto.IsDefault = true;
                }
            }

            var address = new UserAddress
            {
                UserId = userId,
                Label = dto.Label,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                AddressLine = dto.AddressLine,
                City = dto.City,
                State = dto.State,
                PostalCode = dto.PostalCode,
                Country = dto.Country,
                IsDefault = dto.IsDefault,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbUserAddresses.AddAsync(address);
            await _context.SaveChangesAsync();

            var result = new UserAddressDto
            {
                Id = address.Id,
                Label = address.Label,
                FullName = address.FullName,
                PhoneNumber = address.PhoneNumber,
                AddressLine = address.AddressLine,
                City = address.City,
                State = address.State,
                PostalCode = address.PostalCode,
                Country = address.Country,
                IsDefault = address.IsDefault,
                CreatedAt = address.CreatedAt
            };

            return ApiResponse<UserAddressDto>.SuccessResponse(result, "تم إضافة العنوان بنجاح");
            }catch(Exception ex)
            {
                throw new Exception();
            }
        }

        public async Task<ApiResponse> UpdateAddress(string userId, int addressId, UpdateAddressDto dto)
        {
            var address = await _context.TbUserAddresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                return ApiResponse.FailureResponse("العنوان غير موجود");

            // Update fields
            if (dto.Label != null) address.Label = dto.Label;
            if (dto.FullName != null) address.FullName = dto.FullName;
            if (dto.PhoneNumber != null) address.PhoneNumber = dto.PhoneNumber;
            if (dto.AddressLine != null) address.AddressLine = dto.AddressLine;
            if (dto.City != null) address.City = dto.City;
            if (dto.State != null) address.State = dto.State;
            if (dto.PostalCode != null) address.PostalCode = dto.PostalCode;
            if (dto.Country != null) address.Country = dto.Country;

            // Handle default status
            if (dto.IsDefault.HasValue && dto.IsDefault.Value)
            {
                var existingDefaults = await _context.TbUserAddresses
                    .Where(a => a.UserId == userId && a.IsDefault && a.Id != addressId)
                    .ToListAsync();

                foreach (var addr in existingDefaults)
                {
                    addr.IsDefault = false;
                }

                address.IsDefault = true;
            }

            address.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم تحديث العنوان بنجاح");
        }

        public async Task<ApiResponse> DeleteAddress(string userId, int addressId)
        {
            var address = await _context.TbUserAddresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                return ApiResponse.FailureResponse("العنوان غير موجود");

            // If deleting default address, set another as default
            if (address.IsDefault)
            {
                var nextAddress = await _context.TbUserAddresses
                    .Where(a => a.UserId == userId && a.Id != addressId)
                    .OrderByDescending(a => a.CreatedAt)
                    .FirstOrDefaultAsync();

                if (nextAddress != null)
                {
                    nextAddress.IsDefault = true;
                }
            }

            _context.TbUserAddresses.Remove(address);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف العنوان بنجاح");
        }

        public async Task<ApiResponse> SetDefaultAddress(string userId, int addressId)
        {
            var address = await _context.TbUserAddresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);

            if (address == null)
                return ApiResponse.FailureResponse("العنوان غير موجود");

            // Remove default from all other addresses
            var allAddresses = await _context.TbUserAddresses
                .Where(a => a.UserId == userId)
                .ToListAsync();

            foreach (var addr in allAddresses)
            {
                addr.IsDefault = addr.Id == addressId;
            }

            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم تعيين العنوان الافتراضي");
        }
    }
}