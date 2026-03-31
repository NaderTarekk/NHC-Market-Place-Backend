namespace MarketPlace.Domain.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
        public decimal Price { get; set; }
        public decimal OriginalPrice { get; set; }
        public string? MainImage { get; set; }
        public decimal Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsActive { get; set; }
        public int CategoryId { get; set; }
        public int? BrandId { get; set; }
        public string? SKU { get; set; }
        public int StockQuantity { get; set; }
    }
}
