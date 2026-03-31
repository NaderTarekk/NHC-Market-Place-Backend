namespace MarketPlace.Domain.Entities
{
    public class ReturnItem
    {
        public int Id { get; set; }

        // ربط بطلب الإرجاع
        public int ReturnRequestId { get; set; }
        public ReturnRequest ReturnRequest { get; set; } = null!;

        // ربط بالـ OrderItem الأصلي
        public int OrderItemId { get; set; }
        public OrderItem OrderItem { get; set; } = null!;

        // معلومات المنتج (نسخة للحفظ)
        public int ProductId { get; set; }
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string? VariantInfo { get; set; }  // Size: L, Color: Red

        // الكمية
        public int Quantity { get; set; }  // الكمية المرتجعة
        public int OriginalQuantity { get; set; }  // الكمية الأصلية في الطلب

        // السعر
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }

        // التاجر
        public string VendorId { get; set; } = string.Empty;
        public ApplicationUser Vendor { get; set; } = null!;

        // حالة الفحص للمنتج
        public bool? ItemInspectionPassed { get; set; }
        public string? ItemInspectionNotes { get; set; }

        // هل تم إرجاعه للمخزون؟
        public bool ReturnedToStock { get; set; } = false;
        public DateTime? ReturnedToStockAt { get; set; }
    }
}
