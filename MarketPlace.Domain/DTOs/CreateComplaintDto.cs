using System.ComponentModel.DataAnnotations;

namespace MarketPlace.Domain.DTOs
{
    public class CreateComplaintDto
    {
        [Required(ErrorMessage = "العنوان مطلوب")]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        [MaxLength(1000)]
        public string Description { get; set; }

        public int? ProductId { get; set; }
        public int? BrandId { get; set; }
        public string? SellerId { get; set; } // ← string

        [Required]
        public int Type { get; set; }
    }

    public class UpdateComplaintStatusDto
    {
        [Required]
        public int Status { get; set; } // 1=Pending, 2=UnderReview, 3=Resolved, 4=Rejected

        [MaxLength(500)]
        public string AdminResponse { get; set; }
    }

    public class ComplaintResponseDto
    {
        public int Id { get; set; }
        public string CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int? ProductId { get; set; }
        public string ProductName { get; set; }
        public int? BrandId { get; set; }
        public string BrandName { get; set; }
        public string? SellerId { get; set; }
        public string SellerName { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string AdminResponse { get; set; }
        public DateTime? ResponsedAt { get; set; }
    }

    public class BlockBrandDto
    {
        [Required]
        public int BrandId { get; set; }

        [Required(ErrorMessage = "السبب مطلوب")]
        [MaxLength(500)]
        public string Reason { get; set; }
    }

    public class UnblockBrandDto
    {
        [Required]
        public int BrandId { get; set; }
    }

}
