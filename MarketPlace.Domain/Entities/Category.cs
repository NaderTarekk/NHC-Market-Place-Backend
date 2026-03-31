namespace MarketPlace.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? Image { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public int? ParentId { get; set; }
        public virtual Category? Parent { get; set; }

        // 🆕 الأصناف الفرعية
        public virtual ICollection<Category>? Children { get; set; }

        // Navigation
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
