using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class GovernorateRepo : IGovernorate
    {
        private readonly MarketPlaceDbContext _context;

        public GovernorateRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<GovernorateDto>>> GetAll(bool activeOnly = false)
        {
            var query = _context.TbGovernorates.AsQueryable();

            if (activeOnly)
                query = query.Where(g => g.IsActive);

            var governorates = await query
                .OrderBy(g => g.SortOrder)
                .ThenBy(g => g.NameEn)
                .Select(g => MapToDto(g))
                .ToListAsync();

            return ApiResponse<List<GovernorateDto>>.SuccessResponse(governorates);
        }

        public async Task<ApiResponse<GovernorateDto>> GetById(int id)
        {
            var governorate = await _context.TbGovernorates.FindAsync(id);
            if (governorate == null)
                return ApiResponse<GovernorateDto>.FailureResponse("المحافظة غير موجودة");

            return ApiResponse<GovernorateDto>.SuccessResponse(MapToDto(governorate));
        }

        public async Task<ApiResponse<GovernorateDto>> Create(CreateGovernorateDto dto)
        {
            // Check if name exists
            var exists = await _context.TbGovernorates
                .AnyAsync(g => g.NameAr == dto.NameAr || g.NameEn.ToLower() == dto.NameEn.ToLower());

            if (exists)
                return ApiResponse<GovernorateDto>.FailureResponse("المحافظة موجودة بالفعل");

            var governorate = new Governorate
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                ShippingCost = dto.ShippingCost,
                IsFreeShipping = dto.IsFreeShipping,
                SortOrder = dto.SortOrder,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbGovernorates.AddAsync(governorate);
            await _context.SaveChangesAsync();

            return ApiResponse<GovernorateDto>.SuccessResponse(MapToDto(governorate), "تم إضافة المحافظة بنجاح");
        }

        public async Task<ApiResponse<GovernorateDto>> Update(int id, UpdateGovernorateDto dto)
        {
            var governorate = await _context.TbGovernorates.FindAsync(id);
            if (governorate == null)
                return ApiResponse<GovernorateDto>.FailureResponse("المحافظة غير موجودة");

            if (!string.IsNullOrEmpty(dto.NameAr)) governorate.NameAr = dto.NameAr;
            if (!string.IsNullOrEmpty(dto.NameEn)) governorate.NameEn = dto.NameEn;
            if (dto.ShippingCost.HasValue) governorate.ShippingCost = dto.ShippingCost.Value;
            if (dto.IsFreeShipping.HasValue) governorate.IsFreeShipping = dto.IsFreeShipping.Value;
            if (dto.IsActive.HasValue) governorate.IsActive = dto.IsActive.Value;
            if (dto.SortOrder.HasValue) governorate.SortOrder = dto.SortOrder.Value;

            await _context.SaveChangesAsync();

            return ApiResponse<GovernorateDto>.SuccessResponse(MapToDto(governorate), "تم تحديث المحافظة بنجاح");
        }

        public async Task<ApiResponse> Delete(int id)
        {
            var governorate = await _context.TbGovernorates.FindAsync(id);
            if (governorate == null)
                return ApiResponse.FailureResponse("المحافظة غير موجودة");

            // Check if used in orders
            var usedInOrders = await _context.TbOrders.AnyAsync(o => o.GovernorateId == id);
            if (usedInOrders)
            {
                // Soft delete - just deactivate
                governorate.IsActive = false;
                await _context.SaveChangesAsync();
                return ApiResponse.SuccessResponse("تم إلغاء تفعيل المحافظة (مستخدمة في طلبات سابقة)");
            }

            _context.TbGovernorates.Remove(governorate);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف المحافظة بنجاح");
        }

        public async Task<ApiResponse<decimal>> GetShippingCost(int governorateId)
        {
            var governorate = await _context.TbGovernorates.FindAsync(governorateId);
            if (governorate == null)
                return ApiResponse<decimal>.FailureResponse("المحافظة غير موجودة");

            if (!governorate.IsActive)
                return ApiResponse<decimal>.FailureResponse("التوصيل غير متاح لهذه المحافظة");

            var cost = governorate.IsFreeShipping ? 0 : governorate.ShippingCost;
            return ApiResponse<decimal>.SuccessResponse(cost);
        }

        private static GovernorateDto MapToDto(Governorate g)
        {
            return new GovernorateDto
            {
                Id = g.Id,
                NameAr = g.NameAr,
                NameEn = g.NameEn,
                ShippingCost = g.ShippingCost,
                IsFreeShipping = g.IsFreeShipping,
                IsActive = g.IsActive,
                SortOrder = g.SortOrder
            };
        }
    }
}