using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;

        // Customer
        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        // Delivery Agent
        public string? DeliveryAgentId { get; set; }
        public ApplicationUser? DeliveryAgent { get; set; }

        // Shipping Info
        public string ShippingName { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? ShippingCity { get; set; }
        public string? ShippingNotes { get; set; }

        // Governorate
        public int? GovernorateId { get; set; }
        public Governorate? Governorate { get; set; }

        // PromoCode
        public int? PromoCodeId { get; set; }
        public PromoCode? PromoCode { get; set; }

        // Vendor Seen
        public bool IsVendorSeen { get; set; } = false;
        public DateTime? VendorSeenAt { get; set; }

        // Delivery Failure
        public bool HasDeliveryFailure { get; set; } = false;
        public ICollection<DeliveryFailure> DeliveryFailures { get; set; } = new List<DeliveryFailure>();

        // Pricing
        public decimal SubTotal { get; set; }
        public decimal ShippingCost { get; set; } = 0;
        public decimal Discount { get; set; } = 0;
        public decimal Tax { get; set; } = 0;
        public decimal Total { get; set; }

        // Status
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string? PaymentMethod { get; set; }

        // Dates
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        // Navigation
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Stripe
        public string? StripeSessionId { get; set; }
        public string? StripePaymentIntentId { get; set; }

        // qrcode
        public string? QRCodePath { get; set; }

        // ✅ NEW: Customer QR Code (للعميل)
        public string CustomerQRCode { get; set; } = string.Empty;

        // ✅ NEW: Navigation
        public WarehouseOrder? WarehouseOrder { get; set; }
    }
}
