namespace MarketPlace.Domain.Entities
{
    public class PromoCode
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }

        // Discount
        public DiscountType Type { get; set; } = DiscountType.Percentage;
        public decimal Value { get; set; } // نسبة أو مبلغ ثابت
        public decimal? MaxDiscount { get; set; } // أقصى خصم للنسبة
        public decimal? MinOrderAmount { get; set; } // أقل قيمة للطلب

        // Usage
        public int? MaxUsageCount { get; set; } // عدد مرات الاستخدام الكلي
        public int UsedCount { get; set; } = 0;
        public int? MaxUsagePerUser { get; set; } // عدد مرات الاستخدام لكل مستخدم

        // Validity
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public enum DiscountType
    {
        Percentage = 0,  // نسبة مئوية
        FixedAmount = 1  // مبلغ ثابت
    }
}
