// MarketPlace.Domain/Entities/VendorOrder.cs

using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.Entities
{
    public class VendorOrder
    {
        public int Id { get; set; }
        public string VendorOrderBarcode { get; set; } = string.Empty;

        public int ShipmentId { get; set; }
        public Shipment Shipment { get; set; } = null!;

        public string VendorId { get; set; } = string.Empty;
        public ApplicationUser Vendor { get; set; } = null!;
        public string VendorName { get; set; } = string.Empty;
        public string? VendorPhone { get; set; }
        public string? VendorAddress { get; set; }

        public string? DeliveryAgentId { get; set; }
        public ApplicationUser? DeliveryAgent { get; set; }

        public DeliveryType DeliveryType { get; set; } = DeliveryType.ToWarehouse;
        public VendorOrderStatus Status { get; set; } = VendorOrderStatus.Pending;

        // ✅ ADD THIS
        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PickedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<VendorOrderItem> Items { get; set; } = new List<VendorOrderItem>();

        public bool IsCashCollected { get; set; }
        public bool IsSettled { get; set; }
        public bool IsVendorSeen { get; set; }
        public DateTime? SettlementDate { get; set; }
        public bool IsAgentHeadingToVendor { get; set; } = false;
    }
}