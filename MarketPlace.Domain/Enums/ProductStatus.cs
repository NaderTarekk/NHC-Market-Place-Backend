namespace MarketPlace.Domain.Enums
{
    public enum ProductStatus
    {
        Pending = 0,    // في انتظار موافقة الأدمن
        Approved = 1,   // معتمد
        Rejected = 2,   // مرفوض
        Draft = 3       // مسودة
    }
}
