using System.ComponentModel.DataAnnotations.Schema;

namespace MarketPlace.Domain.Entities
{
    public class Banner
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string SubtitleAr { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ButtonText { get; set; } = "Shop Now";
        public string ButtonTextAr { get; set; } = "تسوق الآن";
        public string ButtonLink { get; set; } = "/products";
        public bool IsActive { get; set; } = true;
        [Column("Order")]  // ✅ أضف ده
        public int DisplayOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class FeaturedSection
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string TitleAr { get; set; }
        public string SectionType { get; set; } // products, categories, brands
        public string DisplayType { get; set; } // grid, slider, list
        public int ItemsToShow { get; set; }
        public bool IsActive { get; set; }
        [Column("Order")]  // ✅ Map to database column
        public int DisplayOrder { get; set; } = 0;
        public int Order { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<FeaturedSectionProduct> FeaturedProducts { get; set; }
    }

    public class FeaturedSectionProduct
    {
        public int Id { get; set; }
        public int FeaturedSectionId { get; set; }
        public int ProductId { get; set; }
        public int Order { get; set; }

        public FeaturedSection FeaturedSection { get; set; }
        public Product Product { get; set; }
    }

    public class SectionProduct
    {
        public int Id { get; set; }
        public int FeaturedSectionId { get; set; }
        public int ProductId { get; set; }
        public int Order { get; set; }

        // Navigation Properties
        public FeaturedSection FeaturedSection { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }

    public class Testimonial
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string? CustomerImage { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string CommentAr { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class NewsletterSubscription
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime SubscribedAt { get; set; }
        public DateTime? UnsubscribedAt { get; set; }
    }
}
