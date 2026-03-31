namespace MarketPlace.Domain.DTOs
{
    public class BannerDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string SubtitleAr { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string ButtonText { get; set; } = string.Empty;
        public string ButtonTextAr { get; set; } = string.Empty;
        public string ButtonLink { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateBannerDto
    {
        public string Title { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string SubtitleAr { get; set; } = string.Empty;
        public string ButtonText { get; set; } = "Shop Now";
        public string ButtonTextAr { get; set; } = "تسوق الآن";
        public string ButtonLink { get; set; } = "/products";
        public int? DisplayOrder { get; set; }  // ✅ nullable
        public bool? IsActive { get; set; }
    }

    public class UpdateBannerDto
    {
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Subtitle { get; set; }
        public string? SubtitleAr { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}