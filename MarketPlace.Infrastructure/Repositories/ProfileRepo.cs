using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class ProfileRepo : IProfile
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly MarketPlaceDbContext _context;

        public ProfileRepo(UserManager<ApplicationUser> userManager, MarketPlaceDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<ApiResponse<ProfileDto>> GetProfile(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<ProfileDto>.FailureResponse("المستخدم غير موجود");

            var profile = new ProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                ProfileImage = user.ProfileImage,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Bio = user.Bio,
                CreatedAt = user.CreatedAt,
                // Vendor fields
                BusinessName = user.BusinessName,
                NationalId = user.NationalId,
                CommercialRegistration = user.CommercialRegistration,
                TaxNumber = user.TaxNumber,
                BusinessAddress = user.BusinessAddress,
                IsApproved = user.IsApproved
            };

            return ApiResponse<ProfileDto>.SuccessResponse(profile);
        }

        public async Task<ApiResponse> UpdateProfile(string userId, UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse.FailureResponse("المستخدم غير موجود");

            // Update allowed fields only
            if (!string.IsNullOrEmpty(dto.FullName))
                user.FullName = dto.FullName;

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;

            if (!string.IsNullOrEmpty(dto.ProfileImage))
                user.ProfileImage = dto.ProfileImage;

            if (dto.Address != null)
                user.Address = dto.Address;

            if (dto.City != null)
                user.City = dto.City;

            if (dto.Country != null)
                user.Country = dto.Country;

            if (!string.IsNullOrEmpty(dto.DateOfBirth))
            {
                if (DateTime.TryParse(dto.DateOfBirth, out var date))
                {
                    user.DateOfBirth = date;
                }
            }

            if (dto.Gender != null)
                user.Gender = dto.Gender;

            if (dto.Bio != null)
                user.Bio = dto.Bio;

            // Vendor fields
            if (user.Role == "Vendor")
            {
                if (dto.BusinessName != null)
                    user.BusinessName = dto.BusinessName;

                if (dto.BusinessAddress != null)
                    user.BusinessAddress = dto.BusinessAddress;
            }

            user.UpdatedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return ApiResponse.FailureResponse("حدث خطأ أثناء التحديث");

            return ApiResponse.SuccessResponse("تم تحديث البيانات بنجاح");
        }

        public async Task<ApiResponse<string>> UploadProfileImage(string userId, string imageUrl)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<string>.FailureResponse("المستخدم غير موجود");

            user.ProfileImage = imageUrl;
            user.UpdatedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return ApiResponse<string>.FailureResponse("حدث خطأ أثناء رفع الصورة");

            return ApiResponse<string>.SuccessResponse(imageUrl, "تم رفع الصورة بنجاح");
        }

        public async Task<ApiResponse<ProfileStatsDto>> GetStats(string userId)
        {
            var stats = new ProfileStatsDto
            {
                OrdersCount = await _context.TbOrders.CountAsync(o => o.CustomerId == userId),  // ✅ CustomerId
                WishlistCount = await _context.TbWishlistItems.CountAsync(w => w.UserId == userId),
                ReviewsCount = await _context.TbReviews.CountAsync(r => r.UserId == userId),
                ComplaintsCount = await _context.TbComplaints.CountAsync(c => c.CustomerId == userId)
            };

            return ApiResponse<ProfileStatsDto>.SuccessResponse(stats);
        }
    }
}
