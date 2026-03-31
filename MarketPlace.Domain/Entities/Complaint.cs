using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketPlace.Domain.Entities
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CustomerId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; }

        public int? ProductId { get; set; }
        public int? BrandId { get; set; }
        public string? SellerId { get; set; } // ← string عشان UserId

        [Required]
        public ComplaintType Type { get; set; }

        [Required]
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? AdminResponse { get; set; }
        public DateTime? ResponsedAt { get; set; }

        // Navigation Properties
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [ForeignKey("BrandId")]
        public virtual Brand? Brand { get; set; }

        [ForeignKey("SellerId")]
        public virtual ApplicationUser? Seller { get; set; }

        [ForeignKey("CustomerId")]
        public virtual ApplicationUser? Customer { get; set; }
    }

    public enum ComplaintType
    {
        Product = 1,
        Brand = 2,
        Seller = 3,
        Service = 4,
        Other = 5
    }

    public enum ComplaintStatus
    {
        Pending = 1,
        UnderReview = 2,
        Resolved = 3,
        Rejected = 4
    }
}