namespace MarketPlace.Domain.DTOs
{
    public class CreateReviewDto
    {
        public int ProductId { get; set; }
        public int Rating { get; set; }  // 1-5
        public string? Comment { get; set; }
    }

    public class UpdateReviewDto
    {
        public int? Rating { get; set; }
        public string? Comment { get; set; }
    }

    public class ReviewResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? ProductNameAr { get; set; }
        public string? ProductNameEn { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public int Rating { get; set; }
        public string? ProductImage { get; set; }
        public string? Comment { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReviewFilterParams : PaginationParams
    {
        public int? ProductId { get; set; }
        public bool? IsApproved { get; set; }
        public int? Rating { get; set; }
        public string? SearchTerm { get; set; }
    }
}
