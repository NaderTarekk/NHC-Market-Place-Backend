namespace MarketPlace.Domain.DTOs
{
    public class VendorPrintReportDto
    {
        // معلومات التاجر
        public string VendorId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? NationalId { get; set; }

        // معلومات المتجر
        public string? BusinessName { get; set; }
        public string? CommercialRegistration { get; set; }
        public string? TaxNumber { get; set; }
        public string? BusinessAddress { get; set; }
        public decimal CommissionRate { get; set; }

        // إحصائيات عامة
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }

        // الإحصائيات المالية
        public decimal TotalRevenue { get; set; }
        public decimal VendorEarnings { get; set; }
        public decimal AdminEarnings { get; set; }
        public decimal TotalWithdrawn { get; set; }
        public decimal PendingPayment { get; set; }

        // فترة التقرير
        public DateTime ReportFrom { get; set; }
        public DateTime ReportTo { get; set; }

        // الفواتير/الطلبات
        public List<VendorOrderReportDto> Orders { get; set; } = new();

        // ملخص شهري
        public List<MonthlyRevenueDto> MonthlyRevenue { get; set; } = new();
    }

    public class VendorOrderReportDto
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StatusAr { get; set; } = string.Empty;

        // المبالغ
        public decimal ItemsTotal { get; set; }
        public decimal ShippingShare { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VendorShare { get; set; }
        public decimal AdminShare { get; set; }

        // المنتجات
        public List<VendorOrderItemDto> Items { get; set; } = new();
    }

    public class VendorOrderItemDto
    {
        public int ProductId { get; set; }
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public string? SelectedSize { get; set; }
        public string? SelectedColor { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public int OrdersCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal VendorEarnings { get; set; }
        public decimal AdminEarnings { get; set; }
    }

    public class VendorReportFilterDto
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? Status { get; set; } // All, Completed, Pending, Cancelled
    }
}
