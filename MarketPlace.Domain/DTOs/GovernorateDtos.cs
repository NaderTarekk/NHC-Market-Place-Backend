namespace MarketPlace.Domain.DTOs
{
    public class GovernorateDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public decimal ShippingCost { get; set; }
        public bool IsFreeShipping { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
    }

    public class CreateGovernorateDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public decimal ShippingCost { get; set; } = 0;
        public bool IsFreeShipping { get; set; } = false;
        public int SortOrder { get; set; } = 0;
    }

    public class UpdateGovernorateDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public decimal? ShippingCost { get; set; }
        public bool? IsFreeShipping { get; set; }
        public bool? IsActive { get; set; }
        public int? SortOrder { get; set; }
    }
}