using MarketPlace.Domain.Entities;

namespace MarketPlace.Domain.DTOs
{
    // ===== Shelf DTOs =====
    public class ShelfDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? QRCode { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int OrdersCount { get; set; }
    }

    public class CreateShelfDto
    {
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    // ===== Warehouse Order DTOs =====
    public class WarehouseOrderDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public int? ShelfId { get; set; }
        public string? ShelfCode { get; set; }
        public WarehouseOrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StoredAt { get; set; }
        public DateTime? PickedAt { get; set; }
        public string? Notes { get; set; }
    }

    public class StoreOrderInShelfDto
    {
        public string OrderQRCode { get; set; } = string.Empty;
        public string ShelfQRCode { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }

    public class CustomerOrdersDto
    {
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerQRCode { get; set; } = string.Empty;
        public List<CustomerOrderItemDto> Orders { get; set; } = new();
    }

    public class CustomerOrderItemDto
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string OrderQRCode { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string? ShelfCode { get; set; }
        public WarehouseOrderStatus Status { get; set; }
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PickupOrderDto
    {
        public string OrderQRCode { get; set; } = string.Empty;
    }

    public class SearchWarehouseDto
    {
        public string? OrderNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? QRCode { get; set; }
    }
}