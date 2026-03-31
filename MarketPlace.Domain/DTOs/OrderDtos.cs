// ═══════════════════════════════════════════════════════════════════════════
// FILE: MarketPlace.Domain/DTOs/OrderDtos.cs (UPDATED)
// ═══════════════════════════════════════════════════════════════════════════

using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.DTOs
{
    public class CreateOrderDto
    {
        public string ShippingName { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? ShippingCity { get; set; }
        public string? ShippingNotes { get; set; }
        public string? PaymentMethod { get; set; }

        // ✅ NEW: Governorate ID
        public int? GovernorateId { get; set; }

        // ✅ NEW: Promo Code
        public string? PromoCode { get; set; }

        public DeliveryType DeliveryType { get; set; } = DeliveryType.ToWarehouse;
    }

    public class OrderItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public string VendorId { get; set; } = string.Empty;
        public string? VendorName { get; set; }
        public string? SelectedSize { get; set; }
        public string? SelectedColor { get; set; }
    }

    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string ShippingName { get; set; } = string.Empty;
        public string ShippingPhone { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string? ShippingCity { get; set; }
        public string? ShippingNotes { get; set; }

        // ✅ NEW: Governorate
        public int? GovernorateId { get; set; }
        public string? GovernorateNameAr { get; set; }
        public string? GovernorateNameEn { get; set; }
        
        // qrcode
        public string? QRCodePath { get; set; }
        
        // ✅ NEW: Promo Code
        public string? PromoCodeUsed { get; set; }

        public decimal SubTotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusAr => GetStatusAr(Status);
        public PaymentStatus? PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string? DeliveryAgentId { get; set; }
        public string? DeliveryAgentName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        // ✅ NEW: Vendor Seen
        public bool IsVendorSeen { get; set; }
        public DateTime? VendorSeenAt { get; set; }

        // ✅ NEW: Delivery Failure
        public bool HasDeliveryFailure { get; set; }
        public DeliveryFailureDto? LastDeliveryFailure { get; set; }

        // ✅ NEW: Cancel Info
        public string? CancelReason { get; set; }
        public DateTime? CancelledAt { get; set; }

        public List<OrderItemResponseDto> Items { get; set; } = new();

        public string? ShipmentBarcode { get; set; }
        public ShipmentStatus? ShipmentStatus { get; set; }
        public string? ShipmentStatusAr => ShipmentStatus.HasValue ? GetShipmentStatusAr(ShipmentStatus.Value) : null;
        public bool IsReadyForPickup { get; set; }
        public int VendorOrdersCount { get; set; }
        public int CompletedVendorOrders { get; set; }

        private static string GetShipmentStatusAr(ShipmentStatus status) => status switch
        {
            Domain.Enums.ShipmentStatus.Pending => "في الانتظار",
            Domain.Enums.ShipmentStatus.Processing => "جاري التجهيز",
            Domain.Enums.ShipmentStatus.PartiallyPicked => "جاري التجميع",
            Domain.Enums.ShipmentStatus.ReadyForPickup => "جاهز للاستلام",
            Domain.Enums.ShipmentStatus.OutForDelivery => "في الطريق",
            Domain.Enums.ShipmentStatus.Delivered => "تم التوصيل",
            Domain.Enums.ShipmentStatus.Cancelled => "ملغي",
            _ => "غير معروف"
        };

        private static string GetStatusAr(OrderStatus status) => status switch
        {
            OrderStatus.Pending => "في الانتظار",
            OrderStatus.VendorSeen => "التاجر شاف الطلب",
            OrderStatus.Confirmed => "تم التأكيد",
            OrderStatus.Processing => "جاري التجهيز",
            OrderStatus.Shipped => "تم الشحن",
            OrderStatus.OutForDelivery => "في الطريق",
            OrderStatus.Delivered => "تم التوصيل",
            OrderStatus.DeliveryFailed => "فشل التوصيل",
            OrderStatus.Cancelled => "ملغي",
            OrderStatus.Returned => "مرتجع",
            _ => "غير معروف"
        };
    }

    public class OrderListDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public int ItemsCount { get; set; }
        public decimal Total { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public string? PaymentMethod { get; set; }
        public string StatusAr => Status switch
        {
            OrderStatus.Pending => "في الانتظار",
            OrderStatus.VendorSeen => "التاجر شاف الطلب",
            OrderStatus.Confirmed => "تم التأكيد",
            OrderStatus.Processing => "جاري التجهيز",
            OrderStatus.Shipped => "تم الشحن",
            OrderStatus.OutForDelivery => "في الطريق",
            OrderStatus.Delivered => "تم التوصيل",
            OrderStatus.DeliveryFailed => "فشل التوصيل",
            OrderStatus.Cancelled => "ملغي",
            OrderStatus.Returned => "مرتجع",
            _ => "غير معروف"
        };
        public DateTime CreatedAt { get; set; }

        // ✅ NEW
        public bool IsVendorSeen { get; set; }
        public bool HasDeliveryFailure { get; set; }
    }

    public class OrderFilterDto
    {
        public OrderStatus? Status { get; set; }
        public string? CustomerId { get; set; }
        public string? VendorId { get; set; }
        public string? DeliveryAgentId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    // ✅ NEW: Cancel Order DTO
    public class CancelOrderDto
    {
        public string? Reason { get; set; }
    }
}