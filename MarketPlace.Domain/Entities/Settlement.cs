namespace MarketPlace.Domain.Entities
{
    public class Settlement
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public decimal Amount { get; set; }
        public DateTime SettlementDate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
