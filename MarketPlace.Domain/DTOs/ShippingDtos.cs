using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.DTOs
{
    namespace MarketPlace.Domain.DTOs
    {
        // ==================== Shipment DTOs ====================

        public class ShipmentListDto
        {
            public int Id { get; set; }
            public string ShipmentBarcode { get; set; } = string.Empty;
            public string OrderNumber { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string CustomerPhone { get; set; } = string.Empty;
            public string ShippingAddress { get; set; } = string.Empty;
            public string? ShippingCity { get; set; }
            public int VendorOrdersCount { get; set; }
            public int CompletedVendorOrders { get; set; }
            public ShipmentStatus Status { get; set; }
            public string StatusAr => GetStatusAr(Status);
            public bool IsReadyForPickup { get; set; }
            public DateTime CreatedAt { get; set; }
            public bool HasDeliveryFailure { get; set; }

            private static string GetStatusAr(ShipmentStatus status) => status switch
            {
                ShipmentStatus.Pending => "في الانتظار",
                ShipmentStatus.Processing => "جاري التجهيز",
                ShipmentStatus.PartiallyPicked => "تم استلام جزء",
                ShipmentStatus.ReadyForPickup => "جاهز للاستلام",
                ShipmentStatus.OutForDelivery => "في الطريق",
                ShipmentStatus.Delivered => "تم التوصيل",
                ShipmentStatus.Cancelled => "ملغي",
                _ => "غير معروف"
            };
        }

        public class ShipmentDetailsDto
        {
            public int Id { get; set; }
            public string ShipmentBarcode { get; set; } = string.Empty;
            public int OrderId { get; set; }
            public string OrderNumber { get; set; } = string.Empty;
            public string CustomerId { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string CustomerPhone { get; set; } = string.Empty;
            public string ShippingAddress { get; set; } = string.Empty;
            public string? ShippingCity { get; set; }
            public ShipmentStatus Status { get; set; }
            public string StatusAr => Status switch
            {
                ShipmentStatus.Pending => "في الانتظار",
                ShipmentStatus.Processing => "جاري التجهيز",
                ShipmentStatus.PartiallyPicked => "تم استلام جزء",
                ShipmentStatus.ReadyForPickup => "جاهز للاستلام",
                ShipmentStatus.OutForDelivery => "في الطريق",
                ShipmentStatus.Delivered => "تم التوصيل",
                ShipmentStatus.Cancelled => "ملغي",
                _ => "غير معروف"
            };
            public bool IsReadyForPickup { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime? CompletedAt { get; set; }
            public decimal TotalAmount { get; set; }
            public List<VendorOrderDto> VendorOrders { get; set; } = new();
        }

        // ==================== VendorOrder DTOs ====================
        public class AgentOrdersSummaryDto
        {
            public string AgentId { get; set; }
            public int TotalOrders { get; set; }
            public int DeliveredOrders { get; set; }
            public int PendingOrders { get; set; }
            public decimal TotalAmount { get; set; }
            public List<AgentOrderDetailDto> Orders { get; set; }
        }

        public class AgentOrderDetailDto
        {
            public int VendorOrderId { get; set; }
            public string VendorOrderBarcode { get; set; }
            public string ShipmentBarcode { get; set; }
            public string CustomerName { get; set; }
            public string CustomerPhone { get; set; }
            public string ShippingAddress { get; set; }
            public string ShippingCity { get; set; }
            public VendorOrderStatus Status { get; set; }
            public DeliveryType DeliveryType { get; set; }
            public decimal TotalAmount { get; set; }
            public int ItemsCount { get; set; }
            public DateTime? PickedAt { get; set; }
            public DateTime? DeliveredAt { get; set; }
            public DateTime CreatedAt { get; set; }
        }

        public class VendorOrderDto
        {
            public int Id { get; set; }
            public string VendorOrderBarcode { get; set; } = string.Empty;
            public int ShipmentId { get; set; }
            public string VendorId { get; set; } = string.Empty;
            public string VendorName { get; set; } = string.Empty;
            public string? VendorPhone { get; set; }
            public string? VendorAddress { get; set; }
            public string? DeliveryAgentId { get; set; }
            public string? DeliveryAgentName { get; set; }
            public string? DeliveryAgentPhone { get; set; }
            public DeliveryType DeliveryType { get; set; }
            public string DeliveryTypeAr => DeliveryType == DeliveryType.DirectToCustomer ? "توصيل مباشر للعميل" : "إحضار للمخزن";
            public VendorOrderStatus Status { get; set; }
            public string StatusAr => Status switch
            {
                VendorOrderStatus.Pending => "في الانتظار",
                VendorOrderStatus.Assigned => "تم تعيين مندوب",
                VendorOrderStatus.PickedFromVendor => "تم الاستلام من التاجر",
                VendorOrderStatus.InWarehouse => "في المخزن",
                VendorOrderStatus.OutForDelivery => "في الطريق للعميل",
                VendorOrderStatus.Delivered => "تم التوصيل",
                VendorOrderStatus.Cancelled => "ملغي",
                _ => "غير معروف"
            };
            public DateTime CreatedAt { get; set; }
            public DateTime? PickedAt { get; set; }
            public DateTime? DeliveredAt { get; set; }
            public decimal TotalAmount { get; set; }
            public List<VendorOrderItemDto> Items { get; set; } = new();
        }

        public class VendorOrderItemDto
        {
            public int Id { get; set; }
            public string ItemBarcode { get; set; } = string.Empty;
            public int ProductId { get; set; }
            public string ProductNameAr { get; set; } = string.Empty;
            public string ProductNameEn { get; set; } = string.Empty;
            public string ProductImage { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Total { get; set; }
        }

        // ==================== Assignment DTOs ====================

        public class AssignDeliveryAgentDto
        {
            public int VendorOrderId { get; set; }
            public string DeliveryAgentId { get; set; } = string.Empty;
            public DeliveryType DeliveryType { get; set; }
        }

        public class BulkAssignDto
        {
            public List<int> VendorOrderIds { get; set; } = new();
            public string DeliveryAgentId { get; set; } = string.Empty;
            public DeliveryType DeliveryType { get; set; }
        }

        // ==================== Filter DTOs ====================

        public class ShipmentFilterDto
        {
            public ShipmentStatus? Status { get; set; }
            public string? CustomerId { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int Page { get; set; } = 1;
            public int PageSize { get; set; } = 10;
        }

        public class VendorOrderFilterDto
        {
            public VendorOrderStatus? Status { get; set; }
            public string? VendorId { get; set; }
            public string? DeliveryAgentId { get; set; }
            public DeliveryType? DeliveryType { get; set; }
            public DateTime? FromDate { get; set; }
            public DateTime? ToDate { get; set; }
            public int Page { get; set; } = 1;
            public int PageSize { get; set; } = 10;
        }

        // ==================== Delivery Agent DTOs ====================

        public class DeliveryAgentTaskDto
        {
            public int VendorOrderId { get; set; }
            public string VendorOrderBarcode { get; set; } = string.Empty;
            public string ShipmentBarcode { get; set; } = string.Empty;

            // Vendor Info
            public string VendorName { get; set; } = string.Empty;
            public string? VendorPhone { get; set; }
            public string? VendorAddress { get; set; }
            public int OrderId { get; set; }

            // Customer Info
            public string CustomerName { get; set; } = string.Empty;
            public string CustomerPhone { get; set; } = string.Empty;
            public string ShippingAddress { get; set; } = string.Empty;
            public string? ShippingCity { get; set; }

            public DeliveryType DeliveryType { get; set; }
            public string DeliveryTypeAr => DeliveryType == DeliveryType.DirectToCustomer ? "توصيل مباشر للعميل" : "إحضار للمخزن";
            public VendorOrderStatus Status { get; set; }
            public string StatusAr => Status switch
            {
                VendorOrderStatus.Assigned => "جاهز للاستلام من التاجر",
                VendorOrderStatus.PickedFromVendor => "تم الاستلام - توجه للمخزن/العميل",
                VendorOrderStatus.OutForDelivery => "في الطريق للعميل",
                _ => "غير معروف"
            };
            public int ItemsCount { get; set; }
            public decimal TotalAmount { get; set; }
            public bool IsAgentHeadingToVendor { get; set; }
            public List<VendorOrderItemDto> Items { get; set; } = new();
        }

        public class UpdateDeliveryStatusDto
        {
            public VendorOrderStatus Status { get; set; }
        }

        // ==================== Vendor Dashboard DTOs ====================

        public class VendorPendingOrderDto
        {
            public int VendorOrderId { get; set; }
            public string VendorOrderBarcode { get; set; } = string.Empty;
            public string ShipmentBarcode { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string ShippingCity { get; set; } = string.Empty;
            public VendorOrderStatus Status { get; set; }
            public bool IsAgentHeadingToVendor { get; set; }
            public string? DeliveryAgentName { get; set; }
            public string? DeliveryAgentPhone { get; set; }
            public string StatusAr => Status switch
            {
                VendorOrderStatus.Pending => "في انتظار مندوب",
                VendorOrderStatus.Assigned => IsAgentHeadingToVendor ? "المندوب في الطريق إليك" : "تم تعيين مندوب",
                VendorOrderStatus.PickedFromVendor => "تم التسليم للمندوب",
                VendorOrderStatus.InWarehouse => "في المخزن",
                VendorOrderStatus.OutForDelivery => "المندوب في الطريق للعميل",
                VendorOrderStatus.Delivered => "تم التوصيل للعميل",
                VendorOrderStatus.Cancelled => "ملغي",
                _ => "غير معروف"
            };
            public DateTime CreatedAt { get; set; }
            public int ItemsCount { get; set; }
            public decimal TotalAmount { get; set; }
            public List<VendorOrderItemDto> Items { get; set; } = new();
        }

        // ==================== Delivery Agents List ====================

        public class DeliveryAgentDto
        {
            public string Id { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string? PhoneNumber { get; set; }
            public int ActiveTasksCount { get; set; }
            public int CompletedTasksToday { get; set; }
        }
    }
}
