using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class ProductRepo : IProduct
    {
        private readonly MarketPlaceDbContext _context;

        public ProductRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        #region Read Operations

        public async Task<ApiResponse<ProductResponseDto>> GetById(int id)
        {
            var product = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Vendor)
                     .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return ApiResponse<ProductResponseDto>.FailureResponse("المنتج غير موجود ");

            return ApiResponse<ProductResponseDto>.SuccessResponse(MapToResponse(product));
        }

        public async Task<ApiResponse<ProductResponseDto>> GetBySlug(string slug)
        {
            var product = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Vendor)
                .FirstOrDefaultAsync(p => p.Slug == slug);

            if (product == null)
                return ApiResponse<ProductResponseDto>.FailureResponse("المنتج غير موجود");

            return ApiResponse<ProductResponseDto>.SuccessResponse(MapToResponse(product));
        }

        public async Task<PagedResponse<List<ProductListDto>>> GetAll(ProductFilterDto filter, bool isAdmin = false)
        {
            // ✅ احصل على IDs البراندات المحظورة
            var blockedBrandIds = await _context.TbBrandBlocks
                .Where(bb => bb.IsActive)
                .Select(bb => bb.BrandId)
                .ToListAsync();

            var query = _context.TbProducts
                   .Include(p => p.Category)
                   .Include(p => p.Vendor)
                   .AsQueryable();

            // ✅ فلتر المنتجات من البراندات المحظورة (للكل - Admin و Customer)
            query = query.Where(p => p.BrandId == null || !blockedBrandIds.Contains(p.BrandId.Value));

            // للـ Customer يشوف الـ Active بس، للـ Admin يشوف الكل
            if (!isAdmin)
            {
                query = query.Where(p => p.IsActive && p.Status == ProductStatus.Approved);
            }

            // Filters
            if (!string.IsNullOrEmpty(filter.Search))
            {
                var search = filter.Search.ToLower();
                query = query.Where(p =>
                    p.NameAr.ToLower().Contains(search) ||
                    p.NameEn.ToLower().Contains(search) ||
                    (p.DescriptionAr != null && p.DescriptionAr.ToLower().Contains(search)) ||
                    (p.DescriptionEn != null && p.DescriptionEn.ToLower().Contains(search)));
            }

            if (filter.CategoryId.HasValue)
            {
                var childrenIds = await _context.TbCategories
                    .Where(c => c.ParentId == filter.CategoryId.Value && c.IsActive)
                    .Select(c => c.Id)
                    .ToListAsync();

                if (childrenIds.Any())
                {
                    var categoryIds = new List<int> { filter.CategoryId.Value };
                    categoryIds.AddRange(childrenIds);
                    query = query.Where(p => categoryIds.Contains(p.CategoryId));
                }
                else
                {
                    query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
                }
            }

            if (filter.BrandId.HasValue)
                query = query.Where(p => p.BrandId == filter.BrandId.Value);

            if (!string.IsNullOrEmpty(filter.VendorId))
                query = query.Where(p => p.VendorId == filter.VendorId);

            if (filter.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filter.MaxPrice.Value);

            if (filter.InStock.HasValue && filter.InStock.Value)
                query = query.Where(p => p.Stock > 0);

            if (filter.IsFeatured.HasValue)
                query = query.Where(p => p.IsFeatured == filter.IsFeatured.Value);

            // Sorting
            query = filter.SortBy?.ToLower() switch
            {
                "price" => filter.SortDesc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "name" => filter.SortDesc ? query.OrderByDescending(p => p.NameEn) : query.OrderBy(p => p.NameEn),
                "rating" => filter.SortDesc ? query.OrderByDescending(p => p.Rating) : query.OrderBy(p => p.Rating),
                "sales" => filter.SortDesc ? query.OrderByDescending(p => p.SalesCount) : query.OrderBy(p => p.SalesCount),
                _ => filter.SortDesc ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
            };

            var totalCount = await query.CountAsync();

            var rawList = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var products = rawList.Select(p => MapToListDto(p, !isAdmin)).ToList();

            return PagedResponse<List<ProductListDto>>.SuccessResponse(
                products, filter.Page, filter.PageSize, totalCount);
        }

        public async Task<ApiResponse<List<ProductListDto>>> GetFeatured(int count = 8)
        {
            var raw = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Vendor)
                .Where(p => p.IsActive && p.Status == ProductStatus.Approved && p.IsFeatured)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();

            return ApiResponse<List<ProductListDto>>.SuccessResponse(raw.Select(p => MapToListDto(p)).ToList());
        }

        public async Task<ApiResponse<List<ProductListDto>>> GetByCategory(int categoryId, int count = 8)
        {
            var raw = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Vendor)
                .Where(p => p.IsActive && p.Status == ProductStatus.Approved && p.CategoryId == categoryId)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();

            return ApiResponse<List<ProductListDto>>.SuccessResponse(raw.Select(p => MapToListDto(p)).ToList());
        }

        public async Task<ApiResponse<List<ProductListDto>>> GetRelated(int productId, int count = 4)
        {
            var product = await _context.TbProducts.FindAsync(productId);
            if (product == null)
                return ApiResponse<List<ProductListDto>>.FailureResponse("المنتج غير موجود");

            var raw = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Vendor)
                .Where(p => p.IsActive &&
                           p.Status == ProductStatus.Approved &&
                           p.Id != productId &&
                           p.CategoryId == product.CategoryId)
                .OrderByDescending(p => p.Rating)
                .Take(count)
                .ToListAsync();

            return ApiResponse<List<ProductListDto>>.SuccessResponse(raw.Select(p => MapToListDto(p)).ToList());
        }

        public async Task<ApiResponse<List<ProductListDto>>> GetVendorProducts(string vendorId)
        {
            var raw = await _context.TbProducts
                .Include(p => p.Category)
                .Where(p => p.VendorId == vendorId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return ApiResponse<List<ProductListDto>>.SuccessResponse(raw.Select(p => MapToListDto(p, false)).ToList());
        }

        // MarketPlace.Infrastructure/Repositories/ProductRepo.cs

        public async Task<ApiResponse<ProductResponseDto>> Create(CreateProductDto dto, string vendorId)
        {
            // Validate Category
            var categoryExists = await _context.TbCategories.AnyAsync(c => c.Id == dto.CategoryId && c.IsActive);
            if (!categoryExists)
                return ApiResponse<ProductResponseDto>.FailureResponse("التصنيف غير موجود");

            // Validate Brand
            if (dto.BrandId.HasValue)
            {
                var brandExists = await _context.TbBrands.AnyAsync(b => b.Id == dto.BrandId.Value && b.IsActive);
                if (!brandExists)
                    return ApiResponse<ProductResponseDto>.FailureResponse("العلامة التجارية غير موجودة");
            }

            var product = new Product
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                DescriptionAr = dto.DescriptionAr,
                DescriptionEn = dto.DescriptionEn,
                SKU = GenerateSKU(),
                Price = dto.Price,
                OriginalPrice = dto.OriginalPrice,
                CostPrice = dto.CostPrice,
                Stock = dto.HasVariants ? 0 : dto.Stock,
                LowStockThreshold = dto.LowStockThreshold ?? 5,
                MainImage = dto.MainImage,
                Images = dto.Images,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                VendorId = vendorId,
                IsFeatured = dto.IsFeatured,
                HasVariants = dto.HasVariants,

                // ✅ أضف دول - استخرج المقاسات والألوان من الـ Variants
                Sizes = dto.HasVariants && dto.Variants?.Any() == true
                    ? string.Join(",", dto.Variants.Select(v => v.Size).Distinct().Where(s => !string.IsNullOrEmpty(s)))
                    : null,
                Colors = dto.HasVariants && dto.Variants?.Any() == true
                    ? string.Join(",", dto.Variants.Select(v => v.Color).Distinct().Where(c => !string.IsNullOrEmpty(c)))
                    : null,

                Status = ProductStatus.Pending,
                Slug = GenerateSlug(dto.NameEn),
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbProducts.AddAsync(product);
            await _context.SaveChangesAsync();

            // ✅ Add Variants AFTER SaveChanges
            if (dto.HasVariants && dto.Variants?.Any() == true)
            {
                foreach (var v in dto.Variants)
                {
                    _context.TbProductVariants.Add(new ProductVariant
                    {
                        ProductId = product.Id,
                        Size = v.Size,
                        Color = v.Color,
                        Stock = v.Stock,
                        PriceAdjustment = v.PriceAdjustment,
                        Image = v.Image,
                        IsActive = true
                    });
                }

                await _context.SaveChangesAsync();
            }

            // Load relations
            await _context.Entry(product).Reference(p => p.Category).LoadAsync();
            await _context.Entry(product).Reference(p => p.Vendor).LoadAsync();
            await _context.Entry(product).Collection(p => p.Variants).LoadAsync(); // ✅ Load variants
            if (product.BrandId.HasValue)
                await _context.Entry(product).Reference(p => p.Brand).LoadAsync();

            return ApiResponse<ProductResponseDto>.SuccessResponse(
                MapToResponse(product), "تم إنشاء المنتج بنجاح، في انتظار موافقة الإدارة");
        }
        public async Task<ApiResponse<ProductResponseDto>> Update(int id, UpdateProductDto dto, string userId, bool isAdmin)
        {
            var product = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Vendor)
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return ApiResponse<ProductResponseDto>.FailureResponse("المنتج غير موجود");

            if (!isAdmin && product.VendorId != userId)
                return ApiResponse<ProductResponseDto>.FailureResponse("غير مصرح لك بتعديل هذا المنتج");

            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _context.TbCategories.AnyAsync(c => c.Id == dto.CategoryId.Value && c.IsActive);
                if (!categoryExists)
                    return ApiResponse<ProductResponseDto>.FailureResponse("التصنيف غير موجود");
            }

            if (dto.BrandId.HasValue)
            {
                var brandExists = await _context.TbBrands.AnyAsync(b => b.Id == dto.BrandId.Value && b.IsActive);
                if (!brandExists)
                    return ApiResponse<ProductResponseDto>.FailureResponse("العلامة التجارية غير موجودة");
            }

            // Update basic fields
            if (!string.IsNullOrEmpty(dto.NameAr)) product.NameAr = dto.NameAr;
            if (!string.IsNullOrEmpty(dto.NameEn))
            {
                product.NameEn = dto.NameEn;
                product.Slug = GenerateSlug(dto.NameEn);
            }
            if (dto.DescriptionAr != null) product.DescriptionAr = dto.DescriptionAr;
            if (dto.DescriptionEn != null) product.DescriptionEn = dto.DescriptionEn;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;
            if (dto.OriginalPrice.HasValue) product.OriginalPrice = dto.OriginalPrice.Value;
            if (dto.CostPrice.HasValue) product.CostPrice = dto.CostPrice.Value;
            if (dto.LowStockThreshold.HasValue) product.LowStockThreshold = dto.LowStockThreshold.Value;
            if (!string.IsNullOrEmpty(dto.MainImage)) product.MainImage = dto.MainImage;
            if (dto.Images != null) product.Images = dto.Images;
            if (dto.CategoryId.HasValue) product.CategoryId = dto.CategoryId.Value;
            if (dto.BrandId.HasValue) product.BrandId = dto.BrandId.Value;
            if (dto.IsActive.HasValue) product.IsActive = dto.IsActive.Value;
            if (dto.IsFeatured.HasValue && isAdmin) product.IsFeatured = dto.IsFeatured.Value;
            if (dto.IsActive == true) product.Status = ProductStatus.Approved;
            product.UpdatedAt = DateTime.UtcNow;

            // Handle Variants
            if (dto.HasVariants.HasValue && dto.HasVariants.Value && dto.Variants?.Any() == true)
            {
                product.HasVariants = true;

                product.Sizes = string.Join(",", dto.Variants.Select(v => v.Size).Distinct().Where(s => !string.IsNullOrEmpty(s)));
                product.Colors = string.Join(",", dto.Variants.Select(v => v.Color).Distinct().Where(c => !string.IsNullOrEmpty(c)));

                var oldVariants = await _context.TbProductVariants.Where(v => v.ProductId == id).ToListAsync();
                _context.TbProductVariants.RemoveRange(oldVariants);

                foreach (var v in dto.Variants)
                {
                    _context.TbProductVariants.Add(new ProductVariant
                    {
                        ProductId = product.Id,
                        Size = v.Size,
                        Color = v.Color,
                        Stock = v.Stock,
                        PriceAdjustment = v.PriceAdjustment,
                        Image = v.Image,
                        IsActive = true
                    });
                }

                // Stock = مجموع الـ variants
                product.Stock = dto.Variants.Sum(v => v.Stock);
            }
            else if (dto.HasVariants.HasValue && !dto.HasVariants.Value)
            {
                // شال الـ variants
                product.HasVariants = false;
                product.Sizes = null;
                product.Colors = null;

                var oldVariants = await _context.TbProductVariants.Where(v => v.ProductId == id).ToListAsync();
                _context.TbProductVariants.RemoveRange(oldVariants);

                if (dto.Stock.HasValue)
                    product.Stock = dto.Stock.Value;
            }
            else if (dto.Stock.HasValue && !product.HasVariants)
            {
                // منتج عادي بدون variants
                product.Stock = dto.Stock.Value;
            }

            if (!isAdmin)
                product.Status = ProductStatus.Pending;

            await _context.SaveChangesAsync();

            return ApiResponse<ProductResponseDto>.SuccessResponse(MapToResponse(product), "تم تحديث المنتج بنجاح");
        }
        public async Task<ApiResponse> Delete(int id, string userId, bool isAdmin)
        {
            var product = await _context.TbProducts.FindAsync(id);

            if (product == null)
                return ApiResponse.FailureResponse("المنتج غير موجود");

            // Check permission
            if (!isAdmin && product.VendorId != userId)
                return ApiResponse.FailureResponse("غير مصرح لك بحذف هذا المنتج");

            _context.TbProducts.Remove(product);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف المنتج بنجاح");
        }

        #endregion

        #region Admin Operations

        public async Task<ApiResponse<ProductResponseDto>> UpdateStatus(int id, ProductStatus status)
        {
            var product = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Vendor)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return ApiResponse<ProductResponseDto>.FailureResponse("المنتج غير موجود");

            product.Status = status;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var message = status switch
            {
                ProductStatus.Approved => "تم اعتماد المنتج",
                ProductStatus.Rejected => "تم رفض المنتج",
                _ => "تم تحديث حالة المنتج"
            };

            return ApiResponse<ProductResponseDto>.SuccessResponse(MapToResponse(product, false), message);
        }

        public async Task<PagedResponse<List<ProductListDto>>> GetPendingProducts(int page = 1, int pageSize = 10)
        {
            var query = _context.TbProducts
                .Include(p => p.Category)
                .Where(p => p.Status == ProductStatus.Pending)
                .OrderBy(p => p.CreatedAt);

            var totalCount = await query.CountAsync();

            var raw = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PagedResponse<List<ProductListDto>>.SuccessResponse(
                raw.Select(p => MapToListDto(p, false)).ToList(), page, pageSize, totalCount);
        }

        #endregion

        #region Stats

        public async Task<ApiResponse> IncrementViewCount(int id)
        {
            var product = await _context.TbProducts.FindAsync(id);
            if (product == null)
                return ApiResponse.FailureResponse("المنتج غير موجود");

            product.ViewCount++;
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse();
        }

        #endregion

        #region Helpers

        private static ProductResponseDto MapToResponse(Product p, bool applyMarkup = true)
        {
            var sizes = p.Sizes;
            var colors = p.Colors;
            if (p.HasVariants && p.Variants?.Any() == true)
            {
                if (string.IsNullOrEmpty(sizes))
                    sizes = string.Join(",", p.Variants.Select(v => v.Size).Distinct().Where(s => !string.IsNullOrEmpty(s)));
                if (string.IsNullOrEmpty(colors))
                    colors = string.Join(",", p.Variants.Select(v => v.Color).Distinct().Where(c => !string.IsNullOrEmpty(c)));
            }

            var commissionRate = (applyMarkup ? p.Vendor?.CommissionRate ?? 0 : 0);
            var multiplier = 1 + commissionRate / 100;
            var displayPrice = Math.Round(p.Price * multiplier, 2);
            var displayOriginalPrice = p.OriginalPrice.HasValue
                ? Math.Round(p.OriginalPrice.Value * multiplier, 2)
                : (decimal?)null;

            return new ProductResponseDto
            {
                Id = p.Id,
                NameAr = p.NameAr,
                NameEn = p.NameEn,
                DescriptionAr = p.DescriptionAr,
                DescriptionEn = p.DescriptionEn,
                SKU = p.SKU,
                Price = displayPrice,
                OriginalPrice = displayOriginalPrice,
                DiscountPercentage = displayOriginalPrice.HasValue && displayOriginalPrice > displayPrice
                    ? (int)Math.Round((1 - (displayPrice / displayOriginalPrice.Value)) * 100)
                    : null,
                Stock = p.Stock,
                MainImage = p.MainImage,
                Images = p.Images ?? new(),
                CategoryId = p.CategoryId,
                CostPrice = p.CostPrice,
                CategoryNameAr = p.Category?.NameAr,
                CategoryNameEn = p.Category?.NameEn,
                BrandId = p.BrandId,
                BrandNameAr = p.Brand?.NameAr,
                BrandNameEn = p.Brand?.NameEn,
                VendorId = p.VendorId,
                VendorName = p.Vendor?.FullName,
                Status = p.Status,
                IsActive = p.IsActive,
                IsFeatured = p.IsFeatured,
                ViewCount = p.ViewCount,
                SalesCount = p.SalesCount,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount,
                Slug = p.Slug,
                CreatedAt = p.CreatedAt,
                HasVariants = p.HasVariants,  // ✅ أضف ده
                Sizes = sizes,              // ✅ أضف ده
                Colors = colors,            // ✅ أضف ده
                Variants = p.Variants?.Select(v => new ProductVariantResponseDto  // ✅ أضف ده
                {
                    Id = v.Id,
                    Size = v.Size,
                    Color = v.Color,
                    Stock = v.Stock,
                    PriceAdjustment = v.PriceAdjustment,
                    Image = v.Image
                }).ToList()
            };
        }

        private static ProductListDto MapToListDto(Product p, bool applyMarkup = true)
        {
            var commissionRate = (applyMarkup ? p.Vendor?.CommissionRate ?? 0 : 0);
            var multiplier = 1 + commissionRate / 100;

            var displayPrice = Math.Round(p.Price * multiplier, 2);
            var displayOriginalPrice = p.OriginalPrice.HasValue
                ? Math.Round(p.OriginalPrice.Value * multiplier, 2)
                : (decimal?)null;

            return new ProductListDto
            {
                Id = p.Id,
                NameAr = p.NameAr,
                NameEn = p.NameEn,
                DescriptionEn = p.DescriptionEn,
                DescriptionAr = p.DescriptionAr,
                Price = displayPrice,
                OriginalPrice = displayOriginalPrice,
                CostPrice = p.CostPrice ?? 0,
                DiscountPercentage = displayOriginalPrice.HasValue && displayOriginalPrice > displayPrice
                    ? (int)Math.Round((1 - (displayPrice / displayOriginalPrice.Value)) * 100)
                    : null,
                MainImage = p.MainImage,
                Stock = p.Stock,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount,
                CategoryNameAr = p.Category?.NameAr,
                CategoryNameEn = p.Category?.NameEn,
                IsFeatured = p.IsFeatured,
                IsActive = p.IsActive
            };
        }

        private static string GenerateSKU()
        {
            return $"PRD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        private string GenerateSlug(string name)
        {
            var slug = name.ToLower()
                .Replace(" ", "-")
                .Replace("&", "and");

            // Remove special characters
            slug = System.Text.RegularExpressions.Regex.Replace(slug, @"[^a-z0-9\-]", "");

            // Add unique suffix
            return $"{slug}-{Guid.NewGuid().ToString()[..4]}";
        }

        public async Task<ApiResponse<List<ProductListDto>>> GetTopSelling(int limit = 12)
        {
            // ✅ احصل على IDs البراندات المحظورة
            var blockedBrandIds = await _context.TbBrandBlocks
                .Where(bb => bb.IsActive)
                .Select(bb => bb.BrandId)
                .ToListAsync();

            var raw = await _context.TbProducts
                .Include(p => p.Category)
                .Include(p => p.Vendor)
                .Where(p => p.IsActive &&
                            p.Status == ProductStatus.Approved &&
                            p.Stock > 0 &&
                            (p.BrandId == null || !blockedBrandIds.Contains(p.BrandId.Value)))
                .OrderByDescending(p => p.SalesCount)
                .ThenByDescending(p => p.Rating)
                .Take(limit)
                .ToListAsync();

            return ApiResponse<List<ProductListDto>>.SuccessResponse(raw.Select(p => MapToListDto(p)).ToList());
        }

        #endregion
    }
}