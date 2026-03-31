namespace MarketPlace.Domain.Enums
{
    public enum ReturnStatus
    {
        Pending = 0,              // في انتظار موافقة التاجر
        VendorApproved = 1,       // التاجر وافق - في انتظار Admin
        VendorRejected = 2,       // التاجر رفض
        AdminApproved = 3,        // Admin وافق - جاهز للاستلام
        AdminRejected = 4,        // Admin رفض
        PickupScheduled = 5,      // تم جدولة استلام المرتجع
        PickedUp = 6,             // تم استلام المرتجع من العميل
        InWarehouse = 7,          // المرتجع وصل المخزن
        InspectionPassed = 8,     // تم الفحص - المنتج سليم
        InspectionFailed = 9,     // تم الفحص - المنتج تالف
        RefundProcessing = 10,    // جاري معالجة الاسترداد
        RefundCompleted = 11,     // تم الاسترداد
        Cancelled = 12            // ملغي
    }

    public enum ReturnReason
    {
        DamagedProduct = 0,       // منتج تالف
        WrongProduct = 1,         // منتج غلط
        NotSatisfied = 2,         // غير راضي عن المنتج
        NotAsDescribed = 3,       // لم يطابق الوصف
        Other = 99                // سبب آخر
    }

    public enum RefundMethod
    {
        Wallet = 0,               // إضافة للمحفظة
        DirectRefund = 1          // استرداد مباشر
    }

    public enum ReturnPickupType
    {
        CustomerDropOff = 0,      // العميل يوصل للمخزن
        AgentPickup = 1           // مندوب يستلم من العميل
    }
}
