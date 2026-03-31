using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class BrandRepo : IBrand
    {
        private readonly MarketPlaceDbContext _context;

        public BrandRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<BrandResponseDto>>> GetAll(bool? isActive = null)
        {
            var query = _context.TbBrands.AsQueryable();

            if (isActive.HasValue)
                query = query.Where(b => b.IsActive == isActive.Value);

            var brands = await query
      .Include(b => b.Products)
      .ToListAsync();
            var result = new List<BrandResponseDto>();

            foreach (var b in brands)
            {
                var blockHistory = await _context.TbBrandBlocks
                    .Where(bb => bb.BrandId == b.Id)
                    .OrderByDescending(bb => bb.BlockedAt)
                    .Select(bb => new BlockHistoryDto
                    {
                        Id = bb.Id,
                        Reason = bb.Reason,
                        CreatedAt = bb.BlockedAt,
                        IsActive = bb.IsActive
                    })
                    .ToListAsync();

                result.Add(new BrandResponseDto
                {
                    Id = b.Id,
                    NameAr = b.NameAr,
                    NameEn = b.NameEn,
                    Logo = b.Logo,
                    IsActive = b.IsActive,
                    ProductCount = b.Products?.Count ?? 0,
                    ComplaintsCount = await _context.TbComplaints.CountAsync(c => c.BrandId == b.Id),
                    IsBlocked = blockHistory.Any(bh => bh.IsActive),
                    BlockHistory = blockHistory,
                    BlockReason = _context.TbBrandBlocks
                        .Where(bb => bb.BrandId == b.Id && bb.IsActive)
                        .Select(bb => bb.Reason)
                        .FirstOrDefault(),
                    BlockCount = _context.TbBrandBlocks.Count(bb => bb.BrandId == b.Id)
                });
            }

            return ApiResponse<List<BrandResponseDto>>.SuccessResponse(result);
        }

        public async Task<ApiResponse<BrandResponseDto>> GetById(int id)
        {
            var brand = await _context.TbBrands
                .Where(b => b.Id == id)
                .Select(b => new BrandResponseDto
                {
                    Id = b.Id,
                    NameAr = b.NameAr,
                    NameEn = b.NameEn,
                    Logo = b.Logo,
                    IsActive = b.IsActive,
                    ProductCount = b.Products != null ? b.Products.Count : 0
                })
                .FirstOrDefaultAsync();

            if (brand == null)
                return ApiResponse<BrandResponseDto>.FailureResponse("العلامة التجارية غير موجودة");

            return ApiResponse<BrandResponseDto>.SuccessResponse(brand);
        }

        public async Task<ApiResponse<BrandResponseDto>> Create(CreateBrandDto dto)
        {
            var exists = await _context.TbBrands
                .AnyAsync(b => b.NameAr == dto.NameAr || b.NameEn == dto.NameEn);

            if (exists)
                return ApiResponse<BrandResponseDto>.FailureResponse("العلامة التجارية موجودة مسبقاً");

            var brand = new Brand
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                Logo = dto.Logo,
                IsActive = true
            };

            await _context.TbBrands.AddAsync(brand);
            await _context.SaveChangesAsync();

            return ApiResponse<BrandResponseDto>.SuccessResponse(new BrandResponseDto
            {
                Id = brand.Id,
                NameAr = brand.NameAr,
                NameEn = brand.NameEn,
                Logo = brand.Logo,
                IsActive = brand.IsActive,
                ProductCount = 0
            }, "تم إنشاء العلامة التجارية بنجاح");
        }

        public async Task<ApiResponse<BrandResponseDto>> Update(int id, UpdateBrandDto dto)
        {
            var brand = await _context.TbBrands.FindAsync(id);

            if (brand == null)
                return ApiResponse<BrandResponseDto>.FailureResponse("العلامة التجارية غير موجودة");

            if (!string.IsNullOrEmpty(dto.NameAr)) brand.NameAr = dto.NameAr;
            if (!string.IsNullOrEmpty(dto.NameEn)) brand.NameEn = dto.NameEn;
            if (dto.Logo != null) brand.Logo = dto.Logo;
            if (dto.IsActive.HasValue) brand.IsActive = dto.IsActive.Value;

            await _context.SaveChangesAsync();

            var productCount = await _context.TbProducts.CountAsync(p => p.BrandId == id);

            return ApiResponse<BrandResponseDto>.SuccessResponse(new BrandResponseDto
            {
                Id = brand.Id,
                NameAr = brand.NameAr,
                NameEn = brand.NameEn,
                Logo = brand.Logo,
                IsActive = brand.IsActive,
                ProductCount = productCount
            }, "تم تحديث العلامة التجارية بنجاح");
        }

        public async Task<ApiResponse> Delete(int id)
        {
            var brand = await _context.TbBrands
                .Include(b => b.Products)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (brand == null)
                return ApiResponse.FailureResponse("العلامة التجارية غير موجودة");

            if (brand.Products != null && brand.Products.Any())
                return ApiResponse.FailureResponse("لا يمكن حذف العلامة التجارية لوجود منتجات مرتبطة بها");

            _context.TbBrands.Remove(brand);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف العلامة التجارية بنجاح");
        }
    }
}
