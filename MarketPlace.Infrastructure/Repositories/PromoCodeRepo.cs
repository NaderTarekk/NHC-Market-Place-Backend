using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class PromoCodeRepo : IPromoCode
    {
        private readonly MarketPlaceDbContext _context;

        public PromoCodeRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<PromoCodeDto>>> GetAll()
        {
            var codes = await _context.TbPromoCodes
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return ApiResponse<List<PromoCodeDto>>.SuccessResponse(codes);
        }

        public async Task<ApiResponse<PromoCodeDto>> GetById(int id)
        {
            var code = await _context.TbPromoCodes.FindAsync(id);
            if (code == null)
                return ApiResponse<PromoCodeDto>.FailureResponse("كود الخصم غير موجود");

            return ApiResponse<PromoCodeDto>.SuccessResponse(MapToDto(code));
        }

        public async Task<ApiResponse<PromoCodeDto>> Create(CreatePromoCodeDto dto)
        {
            // Check if code exists
            var exists = await _context.TbPromoCodes.AnyAsync(p => p.Code.ToUpper() == dto.Code.ToUpper());
            if (exists)
                return ApiResponse<PromoCodeDto>.FailureResponse("الكود موجود بالفعل");

            var promoCode = new PromoCode
            {
                Code = dto.Code.ToUpper(),
                DescriptionAr = dto.DescriptionAr,
                DescriptionEn = dto.DescriptionEn,
                Type = dto.Type,
                Value = dto.Value,
                MaxDiscount = dto.MaxDiscount,
                MinOrderAmount = dto.MinOrderAmount,
                MaxUsageCount = dto.MaxUsageCount,
                MaxUsagePerUser = dto.MaxUsagePerUser,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbPromoCodes.AddAsync(promoCode);
            await _context.SaveChangesAsync();

            return ApiResponse<PromoCodeDto>.SuccessResponse(MapToDto(promoCode), "تم إنشاء كود الخصم بنجاح");
        }

        public async Task<ApiResponse<PromoCodeDto>> Update(int id, UpdatePromoCodeDto dto)
        {
            var code = await _context.TbPromoCodes.FindAsync(id);
            if (code == null)
                return ApiResponse<PromoCodeDto>.FailureResponse("كود الخصم غير موجود");

            if (dto.DescriptionAr != null) code.DescriptionAr = dto.DescriptionAr;
            if (dto.DescriptionEn != null) code.DescriptionEn = dto.DescriptionEn;
            if (dto.Value.HasValue) code.Value = dto.Value.Value;
            if (dto.MaxDiscount.HasValue) code.MaxDiscount = dto.MaxDiscount.Value;
            if (dto.MinOrderAmount.HasValue) code.MinOrderAmount = dto.MinOrderAmount.Value;
            if (dto.MaxUsageCount.HasValue) code.MaxUsageCount = dto.MaxUsageCount.Value;
            if (dto.MaxUsagePerUser.HasValue) code.MaxUsagePerUser = dto.MaxUsagePerUser.Value;
            if (dto.StartDate.HasValue) code.StartDate = dto.StartDate.Value;
            if (dto.EndDate.HasValue) code.EndDate = dto.EndDate.Value;
            if (dto.IsActive.HasValue) code.IsActive = dto.IsActive.Value;

            await _context.SaveChangesAsync();

            return ApiResponse<PromoCodeDto>.SuccessResponse(MapToDto(code), "تم تحديث كود الخصم بنجاح");
        }

        public async Task<ApiResponse> Delete(int id)
        {
            var code = await _context.TbPromoCodes.FindAsync(id);
            if (code == null)
                return ApiResponse.FailureResponse("كود الخصم غير موجود");

            _context.TbPromoCodes.Remove(code);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف كود الخصم بنجاح");
        }

        public async Task<ApiResponse<PromoCodeValidationResult>> ValidateCode(string code, decimal orderAmount, string userId)
        {
            var promoCode = await _context.TbPromoCodes
                .FirstOrDefaultAsync(p => p.Code.ToUpper() == code.ToUpper());

            if (promoCode == null)
                return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                {
                    IsValid = false,
                    Message = "كود الخصم غير صحيح"
                });

            // Check if active
            if (!promoCode.IsActive)
                return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                {
                    IsValid = false,
                    Message = "كود الخصم غير فعال"
                });

            // Check date range
            var now = DateTime.UtcNow;
            if (promoCode.StartDate.HasValue && now < promoCode.StartDate.Value)
                return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                {
                    IsValid = false,
                    Message = "كود الخصم لم يبدأ بعد"
                });

            if (promoCode.EndDate.HasValue && now > promoCode.EndDate.Value)
                return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                {
                    IsValid = false,
                    Message = "كود الخصم منتهي الصلاحية"
                });

            // Check min order amount
            if (promoCode.MinOrderAmount.HasValue && orderAmount < promoCode.MinOrderAmount.Value)
                return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                {
                    IsValid = false,
                    Message = $"الحد الأدنى للطلب {promoCode.MinOrderAmount} ر.س"
                });

            // Check total usage
            if (promoCode.MaxUsageCount.HasValue && promoCode.UsedCount >= promoCode.MaxUsageCount.Value)
                return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                {
                    IsValid = false,
                    Message = "تم استنفاد الكود"
                });

            // Check user usage
            if (promoCode.MaxUsagePerUser.HasValue)
            {
                var userUsageCount = await _context.TbPromoCodeUsages
                    .CountAsync(u => u.PromoCodeId == promoCode.Id && u.UserId == userId);

                if (userUsageCount >= promoCode.MaxUsagePerUser.Value)
                    return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
                    {
                        IsValid = false,
                        Message = "لقد استخدمت هذا الكود من قبل"
                    });
            }

            // Calculate discount
            decimal discountAmount;
            if (promoCode.Type == DiscountType.Percentage)
            {
                discountAmount = orderAmount * promoCode.Value / 100;
                if (promoCode.MaxDiscount.HasValue && discountAmount > promoCode.MaxDiscount.Value)
                    discountAmount = promoCode.MaxDiscount.Value;
            }
            else
            {
                discountAmount = promoCode.Value;
                if (discountAmount > orderAmount)
                    discountAmount = orderAmount;
            }

            return ApiResponse<PromoCodeValidationResult>.SuccessResponse(new PromoCodeValidationResult
            {
                IsValid = true,
                DiscountAmount = discountAmount,
                DiscountType = promoCode.Type.ToString(),
                DiscountValue = promoCode.Value,
                Message = promoCode.Type == DiscountType.Percentage
                    ? $"خصم {promoCode.Value}%"
                    : $"خصم {promoCode.Value} ر.س"
            });
        }

        public async Task<ApiResponse> UseCode(string code, string userId, int orderId, decimal discountAmount)
        {
            var promoCode = await _context.TbPromoCodes
                .FirstOrDefaultAsync(p => p.Code.ToUpper() == code.ToUpper());

            if (promoCode == null)
                return ApiResponse.FailureResponse("كود الخصم غير موجود");

            // Increment usage
            promoCode.UsedCount++;

            // Record usage
            var usage = new PromoCodeUsage
            {
                PromoCodeId = promoCode.Id,
                UserId = userId,
                OrderId = orderId,
                DiscountAmount = discountAmount,
                UsedAt = DateTime.UtcNow
            };

            await _context.TbPromoCodeUsages.AddAsync(usage);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse();
        }

        private static PromoCodeDto MapToDto(PromoCode p)
        {
            return new PromoCodeDto
            {
                Id = p.Id,
                Code = p.Code,
                DescriptionAr = p.DescriptionAr,
                DescriptionEn = p.DescriptionEn,
                Type = p.Type.ToString(),
                Value = p.Value,
                MaxDiscount = p.MaxDiscount,
                MinOrderAmount = p.MinOrderAmount,
                MaxUsageCount = p.MaxUsageCount,
                UsedCount = p.UsedCount,
                MaxUsagePerUser = p.MaxUsagePerUser,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt
            };
        }
    }
}