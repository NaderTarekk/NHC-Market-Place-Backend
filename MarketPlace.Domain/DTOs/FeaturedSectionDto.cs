namespace MarketPlace.Domain.DTOs
{
    public class FeaturedSectionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string TitleAr { get; set; } = string.Empty;
        public string SectionType { get; set; } = string.Empty;
        public string DisplayType { get; set; } = string.Empty;
        public int ItemsToShow { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public List<ProductDto>? Products { get; set; }
    }
}
