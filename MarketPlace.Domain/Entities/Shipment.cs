// MarketPlace.Domain/Entities/Shipment.cs

using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.Entities
{
    public class Shipment
    {
        public int Id { get; set; }
        public string ShipmentBarcode { get; set; } = string.Empty;

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? ShippingCity { get; set; }

        public ShipmentStatus Status { get; set; } = ShipmentStatus.Pending;
        public DeliveryType DeliveryType { get; set; } = DeliveryType.ToWarehouse;

        // ✅ ADD THIS
        public decimal TotalAmount { get; set; }

        public bool IsReadyForPickup { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        public ICollection<VendorOrder> VendorOrders { get; set; } = new List<VendorOrder>();

        public bool IsCashCollected { get; set; }
        public bool IsSettled { get; set; }
        public DateTime? SettlementDate { get; set; }
    }
}