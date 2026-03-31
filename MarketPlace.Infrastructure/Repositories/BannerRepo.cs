using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class BannerRepo : IBanner
    {
        private readonly MarketPlaceDbContext _context;

        public BannerRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<BannerDto>>> GetAll(bool activeOnly = false)
        {
            var query = _context.TbBanners.AsQueryable();

            if (activeOnly)
                query = query.Where(b => b.IsActive);

            var banners = await query
                .OrderBy(b => b.DisplayOrder)
                .Select(b => new BannerDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    TitleAr = b.TitleAr,
                    Subtitle = b.Subtitle,
                    SubtitleAr = b.SubtitleAr,
                    ImageUrl = b.ImageUrl,
                    ButtonText = b.ButtonText,
                    ButtonTextAr = b.ButtonTextAr,
                    ButtonLink = b.ButtonLink,
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive
                })
                .ToListAsync();

            return ApiResponse<List<BannerDto>>.SuccessResponse(banners);
        }

        public async Task<ApiResponse<BannerDto>> GetById(int id)
        {
            var banner = await _context.TbBanners.FindAsync(id);
            if (banner == null)
                return ApiResponse<BannerDto>.FailureResponse("البانر غير موجود");

            return ApiResponse<BannerDto>.SuccessResponse(new BannerDto
            {
                Id = banner.Id,
                Title = banner.Title,
                TitleAr = banner.TitleAr,
                Subtitle = banner.Subtitle,
                SubtitleAr = banner.SubtitleAr,
                ImageUrl = banner.ImageUrl,
                ButtonText = banner.ButtonText,
                ButtonTextAr = banner.ButtonTextAr,
                ButtonLink = banner.ButtonLink,
                DisplayOrder = banner.DisplayOrder,
                IsActive = banner.IsActive
            });
        }

        public async Task<ApiResponse<BannerDto>> Create(CreateBannerDto dto, string imageUrl)
        {
            var banner = new Banner
            {
                Title = dto.Title,
                TitleAr = dto.TitleAr,
                Subtitle = dto.Subtitle,
                SubtitleAr = dto.SubtitleAr,
                ImageUrl = imageUrl,
                ButtonText = dto.ButtonText,
                ButtonTextAr = dto.ButtonTextAr,
                ButtonLink = dto.ButtonLink,
                DisplayOrder = dto.DisplayOrder ?? 0,  // ✅ سطر واحد بس
                IsActive = dto.IsActive ?? true,       // ✅ أضف ?? true
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbBanners.AddAsync(banner);
            await _context.SaveChangesAsync();

            return await GetById(banner.Id);
        }

        public async Task<ApiResponse<BannerDto>> Update(int id, UpdateBannerDto dto, string? newImageUrl = null)
        {
            var banner = await _context.TbBanners.FindAsync(id);
            if (banner == null)
                return ApiResponse<BannerDto>.FailureResponse("البانر غير موجود");

            if (dto.Title != null) banner.Title = dto.Title;
            if (dto.TitleAr != null) banner.TitleAr = dto.TitleAr;
            if (dto.Subtitle != null) banner.Subtitle = dto.Subtitle;
            if (dto.SubtitleAr != null) banner.SubtitleAr = dto.SubtitleAr;
            if (dto.ButtonText != null) banner.ButtonText = dto.ButtonText;
            if (dto.ButtonTextAr != null) banner.ButtonTextAr = dto.ButtonTextAr;
            if (dto.ButtonLink != null) banner.ButtonLink = dto.ButtonLink;
            if (dto.DisplayOrder.HasValue) banner.DisplayOrder = dto.DisplayOrder.Value;
            if (dto.IsActive.HasValue) banner.IsActive = dto.IsActive.Value;
            if (!string.IsNullOrEmpty(newImageUrl)) banner.ImageUrl = newImageUrl;

            banner.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return await GetById(id);
        }

        public async Task<ApiResponse> Delete(int id)
        {
            var banner = await _context.TbBanners.FindAsync(id);
            if (banner == null)
                return ApiResponse.FailureResponse("البانر غير موجود");

            _context.TbBanners.Remove(banner);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف البانر");
        }

        public async Task<ApiResponse> Reorder(List<int> bannerIds)
        {
            for (int i = 0; i < bannerIds.Count; i++)
            {
                var banner = await _context.TbBanners.FindAsync(bannerIds[i]);
                if (banner != null)
                {
                    banner.DisplayOrder = i;
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم ترتيب البانرات");
        }
    }
}