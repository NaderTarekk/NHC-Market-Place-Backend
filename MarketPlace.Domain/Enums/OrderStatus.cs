namespace MarketPlace.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 0,           // في الانتظار
        VendorSeen = 1,        // ✅ NEW: التاجر شاف الطلب
        Confirmed = 2,         // تم التأكيد
        Processing = 3,        // جاري التجهيز
        Shipped = 4,           // تم الشحن
        OutForDelivery = 5,    // في الطريق
        Delivered = 6,         // تم التوصيل
        DeliveryFailed = 7,    // ✅ NEW: فشل التوصيل
        Cancelled = 8,         // ملغي
        Returned = 9           // مرتجع
    }

    public enum PaymentStatus
    {
        Pending = 0,    // في الانتظار
        Paid = 1,       // مدفوع
        Failed = 2,     // فشل
        Refunded = 3    // مسترد
    }

    public enum ShipmentStatus
    {
        Pending = 0,           // في الانتظار
        Processing = 1,        // جاري التجهيز
        PartiallyPicked = 2,   // تم استلام بعض المنتجات
        ReadyForPickup = 3,    // جاهز للاستلام من المخزن
        OutForDelivery = 4,    // في الطريق للعميل
        Delivered = 5,         // تم التوصيل
        Cancelled = 6          // ملغي
    }

    public enum VendorOrderStatus
    {
        Pending = 0,           // في انتظار تعيين مندوب
        Assigned = 1,          // تم تعيين مندوب
        PickedFromVendor = 2,  // تم الاستلام من التاجر
        InWarehouse = 3,       // في المخزن
        OutForDelivery = 4,    // في الطريق للعميل
        Delivered = 5,         // تم التوصيل للعميل
        Cancelled = 6          // ملغي
    }

    public enum DeliveryType
    {
        ToWarehouse = 0,       // إحضار للمخزن أولاً
        DirectToCustomer = 1   // توصيل مباشر للعميل
    }
}
