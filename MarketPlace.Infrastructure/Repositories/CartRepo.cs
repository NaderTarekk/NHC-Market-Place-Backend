// Infrastructure/Repositories/CartRepo.cs

using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class CartRepo : ICart
    {
        private readonly MarketPlaceDbContext _context;

        public CartRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<CartResponseDto>> GetUserCart(string userId)
        {
            var cartItems = await _context.TbCartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p.Vendor)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            var items = cartItems.Select(c =>
            {
                var commissionRate = c.Product.Vendor?.CommissionRate ?? 0;
                var displayPrice = Math.Round(c.Product.Price * (1 + commissionRate / 100m), 2);
                return new CartItemDto
                {
                    Id = c.Id,
                    ProductId = c.ProductId,
                    ProductNameAr = c.Product.NameAr,
                    ProductNameEn = c.Product.NameEn,
                    ProductImage = c.Product.MainImage,
                    Price = displayPrice,
                    OriginalPrice = c.Product.OriginalPrice,
                    Quantity = c.Quantity,
                    Stock = c.Product.Stock,
                    SelectedSize = c.SelectedSize,
                    SelectedColor = c.SelectedColor,
                    HasVariants = c.Product.HasVariants,
                    PriceAdjustment = c.PriceAdjustment
                };
            }).ToList();

            return ApiResponse<CartResponseDto>.SuccessResponse(new CartResponseDto { Items = items });
        }

        public async Task<ApiResponse<CartResponseDto>> AddItem(string userId, AddCartItemDto dto)
        {
            var product = await _context.TbProducts
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == dto.ProductId && p.IsActive && p.Status == ProductStatus.Approved);

            if (product == null)
                return ApiResponse<CartResponseDto>.FailureResponse("المنتج غير موجود");

            int availableStock = product.Stock;
            decimal priceAdjustment = 0;

            if (product.HasVariants && !string.IsNullOrEmpty(dto.SelectedSize) && !string.IsNullOrEmpty(dto.SelectedColor))
            {
                var variant = product.Variants?.FirstOrDefault(v =>
                    v.Size == dto.SelectedSize && v.Color == dto.SelectedColor);

                if (variant == null)
                    return ApiResponse<CartResponseDto>.FailureResponse("هذا الاختيار غير متوفر");

                availableStock = variant.Stock;
                priceAdjustment = variant.PriceAdjustment ?? 0;  // ✅ من الـ variant
            }
            else if (product.HasVariants)
            {
                return ApiResponse<CartResponseDto>.FailureResponse("يرجى اختيار المقاس واللون");
            }

            if (availableStock < dto.Quantity)
                return ApiResponse<CartResponseDto>.FailureResponse("الكمية المطلوبة غير متوفرة");

            var existingItem = await _context.TbCartItems
                .FirstOrDefaultAsync(c => c.UserId == userId
                    && c.ProductId == dto.ProductId
                    && c.SelectedSize == dto.SelectedSize
                    && c.SelectedColor == dto.SelectedColor);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                if (existingItem.Quantity > availableStock)
                    existingItem.Quantity = availableStock;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    SelectedSize = dto.SelectedSize,
                    SelectedColor = dto.SelectedColor,
                    PriceAdjustment = priceAdjustment,  // ✅
                    CreatedAt = DateTime.UtcNow
                };
                await _context.TbCartItems.AddAsync(cartItem);
            }

            await _context.SaveChangesAsync();
            return await GetUserCart(userId);
        }

        public async Task<ApiResponse<CartResponseDto>> UpdateQuantity(string userId, int productId, int quantity)
        {
            var item = await _context.TbCartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (item == null)
                return ApiResponse<CartResponseDto>.FailureResponse("العنصر غير موجود في السلة");

            if (quantity <= 0)
            {
                _context.TbCartItems.Remove(item);
            }
            else
            {
                if (quantity > item.Product.Stock)
                    return ApiResponse<CartResponseDto>.FailureResponse("الكمية المطلوبة غير متوفرة");

                item.Quantity = quantity;
                item.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return await GetUserCart(userId);
        }

        public async Task<ApiResponse> RemoveItem(string userId, int productId)
        {
            var item = await _context.TbCartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (item == null)
                return ApiResponse.FailureResponse("العنصر غير موجود في السلة");

            _context.TbCartItems.Remove(item);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف العنصر من السلة");
        }

        public async Task<ApiResponse> ClearCart(string userId)
        {
            var items = await _context.TbCartItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            _context.TbCartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم تفريغ السلة");
        }
    }
}