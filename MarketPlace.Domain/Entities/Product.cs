using MarketPlace.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketPlace.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        // Basic Info
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public string SKU { get; set; } = string.Empty;  // Stock Keeping Unit

        // Pricing
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }  // للخصم
        public decimal? CostPrice { get; set; }  // سعر التكلفة (للتاجر)

        // Inventory
        public int Stock { get; set; }
        public int? LowStockThreshold { get; set; } = 5;  // تنبيه عند وصول المخزون

        // Media
        public string MainImage { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new List<string>();  // صور إضافية

        // Relations
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public string VendorId { get; set; } = string.Empty;  // التاجر
        public ApplicationUser Vendor { get; set; } = null!;

        public int? BrandId { get; set; }  // اختياري
        public Brand? Brand { get; set; }

        // Status
        public ProductStatus Status { get; set; } = ProductStatus.Pending;
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;  // منتج مميز

        // Stats
        public int ViewCount { get; set; } = 0;
        public int SalesCount { get; set; } = 0;
        public decimal Rating { get; set; } = 0;
        public int ReviewCount { get; set; } = 0;

        // SEO
        public string? Slug { get; set; }  // URL friendly
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }

        // Dates
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public ICollection<Review>? Reviews { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
        public ICollection<WishlistItem>? WishlistItems { get; set; }

        public string? Sizes { get; set; } // JSON array: ["S","M","L","XL"]
        public string? Colors { get; set; } // JSON array: ["Red","Blue","Black"]
        public bool HasVariants { get; set; }

        public ICollection<ProductVariant>? Variants { get; set; }
    }
}
