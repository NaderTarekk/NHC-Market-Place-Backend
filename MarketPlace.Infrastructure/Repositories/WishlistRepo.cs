using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class WishlistRepo : IWishlist
    {
        private readonly MarketPlaceDbContext _context;

        public WishlistRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<WishlistItemDto>>> GetUserWishlist(string userId)
        {
            var items = await _context.TbWishlistItems
                .Include(w => w.Product)
                .Where(w => w.UserId == userId && w.Product.IsActive && w.Product.Status == ProductStatus.Approved)
                .OrderByDescending(w => w.CreatedAt)
                .Select(w => new WishlistItemDto
                {
                    Id = w.Id,
                    ProductId = w.ProductId,
                    ProductNameAr = w.Product.NameAr,
                    ProductNameEn = w.Product.NameEn,
                    ProductImage = w.Product.MainImage,
                    Price = w.Product.Price,
                    OriginalPrice = w.Product.OriginalPrice,
                    Stock = w.Product.Stock,
                    AddedAt = w.CreatedAt
                })
                .ToListAsync();

            return ApiResponse<List<WishlistItemDto>>.SuccessResponse(items);
        }

        public async Task<ApiResponse> AddItem(string userId, int productId)
        {
            var product = await _context.TbProducts
                .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive && p.Status == ProductStatus.Approved);

            if (product == null)
                return ApiResponse.FailureResponse("المنتج غير موجود");

            var exists = await _context.TbWishlistItems
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);

            if (exists)
                return ApiResponse.FailureResponse("المنتج موجود في المفضلة مسبقاً");

            var item = new WishlistItem
            {
                UserId = userId,
                ProductId = productId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbWishlistItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تمت الإضافة للمفضلة");
        }

        public async Task<ApiResponse> RemoveItem(string userId, int productId)
        {
            var item = await _context.TbWishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (item == null)
                return ApiResponse.FailureResponse("المنتج غير موجود في المفضلة");

            _context.TbWishlistItems.Remove(item);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تمت الإزالة من المفضلة");
        }

        public async Task<ApiResponse> Toggle(string userId, int productId)
        {
            var item = await _context.TbWishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ProductId == productId);

            if (item != null)
            {
                _context.TbWishlistItems.Remove(item);
                await _context.SaveChangesAsync();
                return ApiResponse.SuccessResponse("تمت الإزالة من المفضلة");
            }

            return await AddItem(userId, productId);
        }

        public async Task<ApiResponse<bool>> IsInWishlist(string userId, int productId)
        {
            var exists = await _context.TbWishlistItems
                .AnyAsync(w => w.UserId == userId && w.ProductId == productId);

            return ApiResponse<bool>.SuccessResponse(exists);
        }
    }
}