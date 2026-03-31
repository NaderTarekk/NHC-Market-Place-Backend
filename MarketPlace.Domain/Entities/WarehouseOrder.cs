namespace MarketPlace.Domain.Entities
{
    public enum WarehouseOrderStatus
    {
        Created = 0,
        OnTheWayToWarehouse = 1,
        InWarehouse = 2,
        ReadyForPickup = 3,
        PickedUp = 4
    }

    public class WarehouseOrder
    {
        public int Id { get; set; }

        // Order Reference
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // Shelf Reference
        public int? ShelfId { get; set; }
        public Shelf? Shelf { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StoredAt { get; set; } // تاريخ وضعه في الرف
        public DateTime? PickedAt { get; set; } // تاريخ استلام العميل

        // Status
        public WarehouseOrderStatus Status { get; set; } = WarehouseOrderStatus.Created;

        // Stored By (موظف المخزن)
        public string? StoredById { get; set; }
        public ApplicationUser? StoredBy { get; set; }

        // Notes
        public string? Notes { get; set; }
    }
}