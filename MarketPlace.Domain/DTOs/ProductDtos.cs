using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.DTOs
{
    // Create
    public class CreateProductDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public int Stock { get; set; }
        public int? LowStockThreshold { get; set; }
        public string MainImage { get; set; } = string.Empty;
        public List<string>? Images { get; set; }
        public int CategoryId { get; set; }
        public int? BrandId { get; set; }
        public bool IsFeatured { get; set; } = false;
        public bool HasVariants { get; set; }
        public List<ProductVariantDto>? Variants { get; set; }
    }

    public class ProductVariantDto
    {
        public string? Size { get; set; }
        public string? Color { get; set; }
        public int Stock { get; set; }
        public decimal? PriceAdjustment { get; set; }
        public string? Image { get; set; }
    }

    // Update
    public class UpdateProductDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public decimal? Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public int? Stock { get; set; }
        public int? LowStockThreshold { get; set; }
        public string? MainImage { get; set; }
        public List<string>? Images { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? HasVariants { get; set; }
        public List<ProductVariantDto>? Variants { get; set; }

    }

    // Update Status (Admin)
    public class UpdateProductStatusDto
    {
        public ProductStatus Status { get; set; }
    }

    // Response
    public class ProductResponseDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public string SKU { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public int? DiscountPercentage { get; set; }
        public int Stock { get; set; }
        public bool InStock => Stock > 0;
        public string MainImage { get; set; } = string.Empty;
        public List<string>? Images { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryNameAr { get; set; }
        public string? CategoryNameEn { get; set; }
        public int? BrandId { get; set; }
        public string? BrandNameAr { get; set; }
        public string? BrandNameEn { get; set; }
        public string VendorId { get; set; } = string.Empty;
        public string? VendorName { get; set; }
        public ProductStatus Status { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public int ViewCount { get; set; }
        public int SalesCount { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public string? Slug { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool HasVariants { get; set; }  // ✅ أضف ده
        public string? Sizes { get; set; }     // ✅ أضف ده
        public string? Colors { get; set; }    // ✅ أضف ده
        public List<ProductVariantResponseDto>? Variants { get; set; }
    }

    public class ProductVariantResponseDto
    {
        public int Id { get; set; }
        public string? Size { get; set; }
        public string? Color { get; set; }
        public int Stock { get; set; }
        public decimal? PriceAdjustment { get; set; }
        public string? Image { get; set; }
    }

    // List Response (Simplified)
    public class ProductListDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; } = string.Empty;
        public string? DescriptionEn { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public decimal? OriginalPrice { get; set; }
        public int? DiscountPercentage { get; set; }
        public string MainImage { get; set; } = string.Empty;
        public int Stock { get; set; }
        public bool InStock => Stock > 0;
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public string? CategoryNameAr { get; set; }
        public string? CategoryNameEn { get; set; }
        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; }
        public int Status { get; set; }
    }

    // Filter
    public class ProductFilterDto
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? VendorId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool? InStock { get; set; }
        public bool? IsFeatured { get; set; }
        public ProductStatus? Status { get; set; }
        public bool? IsActive { get; set; }
        public string? SortBy { get; set; }  // price, name, rating, newest, sales
        public bool SortDesc { get; set; } = true;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }
}