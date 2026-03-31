namespace MarketPlace.Domain.DTOs
{
    public class VendorDashboardDto
    {
        // Stats
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int PendingProducts { get; set; }
        public int RejectedProducts { get; set; }
        public int OutOfStockProducts { get; set; }

        public decimal CommissionRate { get; set; }
        // Sales
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }

        // Revenue
        public decimal TotalRevenue { get; set; }
        public decimal ThisMonthRevenue { get; set; }
        public decimal LastMonthRevenue { get; set; }

        // Reviews
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }

        // Views
        public int TotalViews { get; set; }
        public int ThisMonthViews { get; set; }

        // Recent Activity
        public List<RecentOrderDto> RecentOrders { get; set; } = new();
        public List<ProductListDto> TopSellingProducts { get; set; } = new();
        public List<ProductListDto> LowStockProducts { get; set; } = new();

        public decimal PendingWithdrawal { get; set; }
        public decimal TotalWithdrawn { get; set; }
    }

    public class RecentOrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<OrderItemSummaryDto> Items { get; set; } = new();
        public bool IsVendorSeen { get; set; }
        public int VendorOrderId { get; set; }
        public int VendorOrderStatus { get; set; }
        public decimal VendorSubTotal { get; set; }
        public decimal VendorShippingShare { get; set; }
    }

    public class OrderItemSummaryDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public string ProductNameAr { get; set; } = string.Empty;
        public string ProductNameEn { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }

    public class VendorSalesReportDto
    {
        public DateTime Date { get; set; }
        public int OrdersCount { get; set; }
        public decimal Revenue { get; set; }
        public int ProductsSold { get; set; }
    }
}
