namespace MarketPlace.Domain.Entities
{
    public class PromoCodeUsage
    {
        public int Id { get; set; }
        public int PromoCodeId { get; set; }
        public PromoCode PromoCode { get; set; } = null!;
        public string UserId { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime UsedAt { get; set; } = DateTime.UtcNow;
    }
}
