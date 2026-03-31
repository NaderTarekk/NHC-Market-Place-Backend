namespace MarketPlace.Domain.Entities
{
    public class DeliveryFailure
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public DeliveryFailureReason Reason { get; set; }
        public string? OtherReason { get; set; }

        // ✅ Use DeliveryOption instead of CustomerDeliveryChoice
        public DeliveryOption? CustomerChoice { get; set; }
        public string? CustomerNotes { get; set; }

        public bool IsResolved { get; set; } = false;
        public DateTime? ResolvedAt { get; set; }
        public string? ResolvedById { get; set; }
        public ApplicationUser? ResolvedBy { get; set; }

        public string ReportedById { get; set; } = string.Empty;
        public ApplicationUser? ReportedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum DeliveryFailureReason
    {
        CustomerNotAvailable = 0,
        WrongAddress = 1,
        CustomerRefused = 2,
        CustomerRequestedDelay = 3,
        PhoneNotAnswered = 4,
        AreaNotAccessible = 5,
        Other = 99
    }

    public enum DeliveryOption
    {
        HomeDelivery = 0,
        PickupFromCompany = 1
    }
}