using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.Entities
{
    public class ReturnRequest
    {
        public int Id { get; set; }

        // Barcode للتتبع
        public string ReturnBarcode { get; set; } = string.Empty;  // RET-XXXXXX

        // ربط بالطلب الأصلي
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        // العميل
        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        // التاجر (لو الطلب من تاجر واحد)
        public string? VendorId { get; set; }
        public ApplicationUser? Vendor { get; set; }

        // سبب الإرجاع
        public ReturnReason Reason { get; set; }
        public string? ReasonDetails { get; set; }  // تفاصيل إضافية

        // صور المنتج (للإثبات)
        public List<string> Images { get; set; } = new List<string>();

        // الحالة
        public ReturnStatus Status { get; set; } = ReturnStatus.Pending;

        // موافقة التاجر
        public bool? VendorApproval { get; set; }
        public string? VendorNotes { get; set; }
        public DateTime? VendorResponseAt { get; set; }

        // موافقة الأدمن
        public bool? AdminApproval { get; set; }
        public string? AdminNotes { get; set; }
        public string? AdminId { get; set; }
        public ApplicationUser? Admin { get; set; }
        public DateTime? AdminResponseAt { get; set; }

        // استلام المرتجع
        public ReturnPickupType? PickupType { get; set; }
        public string? DeliveryAgentId { get; set; }
        public ApplicationUser? DeliveryAgent { get; set; }
        public DateTime? ScheduledPickupDate { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? ReceivedInWarehouseAt { get; set; }

        // الفحص
        public bool? InspectionPassed { get; set; }
        public string? InspectionNotes { get; set; }
        public string? InspectedById { get; set; }
        public ApplicationUser? InspectedBy { get; set; }
        public DateTime? InspectedAt { get; set; }

        // الاسترداد
        public RefundMethod? RefundMethod { get; set; }
        public decimal RefundAmount { get; set; }
        public decimal ShippingDeduction { get; set; }  // خصم الشحن من التاجر
        public decimal TotalRefund { get; set; }  // المبلغ النهائي للعميل
        public DateTime? RefundedAt { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<ReturnItem> Items { get; set; } = new List<ReturnItem>();
    }
}
