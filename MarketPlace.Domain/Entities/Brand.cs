namespace MarketPlace.Domain.Entities
{
    public class Brand
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? Logo { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<Product>? Products { get; set; }
    }
}
