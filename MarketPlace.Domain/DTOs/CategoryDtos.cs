namespace MarketPlace.Domain.DTOs
{
    public class CreateCategoryDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? Image { get; set; }

        public int? ParentId { get; set; }
    }

    public class UpdateCategoryDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public bool? IsActive { get; set; }
        public string? Image { get; set; }
        public int? ParentId { get; set; }
    }

    public class CategoryResponseDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProductCount { get; set; }
        public string? Image { get; set; }

        // 🆕 Parent Info
        public int? ParentId { get; set; }
        public string? ParentNameAr { get; set; }
        public string? ParentNameEn { get; set; }

        // 🆕 Children
        public List<CategoryResponseDto>? Children { get; set; }

        // 🆕 Helper Properties
        public bool IsParent => ParentId == null;
        public int ChildrenCount => Children?.Count ?? 0;
    }
}
