using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.DTOs
{
    public class AdminDashboardDto
    {
        // Users Stats
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int BannedUsers { get; set; }
        public int NewUsersToday { get; set; }
        public int NewUsersThisWeek { get; set; }
        public int NewUsersThisMonth { get; set; }

        // Vendors Stats
        public int TotalVendors { get; set; }
        public int ActiveVendors { get; set; }
        public int PendingVendors { get; set; }

        // Products Stats
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int PendingProducts { get; set; }
        public int RejectedProducts { get; set; }
        public int OutOfStockProducts { get; set; }

        // Orders Stats
        public int TotalOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ProcessingOrders { get; set; }
        public int ShippedOrders { get; set; }
        public int DeliveredOrders { get; set; }
        public int CancelledOrders { get; set; }

        // Revenue Stats
        public decimal TotalRevenue { get; set; }
        public decimal RevenueToday { get; set; }
        public decimal RevenueThisWeek { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public decimal AverageOrderValue { get; set; }

        // Reviews Stats
        public int TotalReviews { get; set; }
        public double AverageRating { get; set; }

        // Promo Codes Stats
        public int TotalPromoCodes { get; set; }
        public int ActivePromoCodes { get; set; }
        public decimal TotalDiscountGiven { get; set; }

        // Recent Activity
        public List<RecentActivityDto> RecentActivities { get; set; } = new();
        public List<TopSellingProductDto> TopSellingProducts { get; set; } = new();
        public List<TopVendorDto> TopVendors { get; set; } = new();
        public List<RevenueChartDto> RevenueChart { get; set; } = new();
        public List<OrdersChartDto> OrdersChart { get; set; } = new();
    }

    public class RecentActivityDto
    {
        public string Type { get; set; } = string.Empty; // Order, User, Product, Review
        public string Message { get; set; } = string.Empty;
        public string MessageAr { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
    }

    public class TopSellingProductDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? MainImage { get; set; }
        public decimal Price { get; set; }
        public int TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class TopVendorDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class RevenueChartDto
    {
        public string Date { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int Orders { get; set; }
    }

    public class OrdersChartDto
    {
        public string Date { get; set; } = string.Empty;
        public int Pending { get; set; }
        public int Processing { get; set; }
        public int Delivered { get; set; }
        public int Cancelled { get; set; }
    }

    // ═══════════════════════════════════════════════
    // USER MANAGEMENT
    // ═══════════════════════════════════════════════
    public class AdminUserDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsBanned { get; set; }
        public string? BanReason { get; set; }
        public DateTime? BannedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }

        // Stats
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public int TotalReviews { get; set; }

        // For Vendors
        public int? TotalProducts { get; set; }
        public decimal? TotalEarnings { get; set; }
    }

    public class UserFilterDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Search { get; set; }
        public string? Role { get; set; } // All, Admin, Vendor, Customer
        public string? Status { get; set; } // All, Active, Banned
        public string? SortBy { get; set; } = "newest";
        public bool SortDesc { get; set; } = true;
    }

    public class UpdateUserDto
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }

    public class BanUserDto
    {
        public string Reason { get; set; } = string.Empty;
        public string ReasonAr { get; set; } = string.Empty;
    }

    // ═══════════════════════════════════════════════
    // SALES REPORT
    // ═══════════════════════════════════════════════
    public class SalesReportFilterDto
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? GroupBy { get; set; } = "day"; // day, week, month
        public string? VendorId { get; set; }
        public int? CategoryId { get; set; }
    }

    public class SalesReportDto
    {
        public string Period { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public int OrdersCount { get; set; }
        public int ProductsSold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Discount { get; set; }
        public decimal NetRevenue { get; set; }
        public decimal AverageOrderValue { get; set; }
    }

    public class SalesReportSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal NetRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalProductsSold { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal GrowthPercentage { get; set; }
        public List<SalesReportDto> Data { get; set; } = new();
    }

    // ═══════════════════════════════════════════════
    // INVENTORY REPORT
    // ═══════════════════════════════════════════════
    public class InventoryReportDto
    {
        public int TotalProducts { get; set; }
        public int InStockProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public List<InventoryItemDto> Items { get; set; } = new();
    }

    public class InventoryItemDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? MainImage { get; set; }
        public string? SKU { get; set; }
        public int Stock { get; set; }
        public int LowStockThreshold { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public decimal StockValue { get; set; }
        public string Status { get; set; } = string.Empty; // InStock, LowStock, OutOfStock
        public string? VendorName { get; set; }
        public bool IsActive { get; set; }
    }


    // MarketPlace.Domain/DTOs/AdminReportsDto.cs

    // ═══════════════════════════════════════════════
    // VENDOR DETAILED REPORT
    // ═══════════════════════════════════════════════
    public class VendorDetailedReportDto
    {
        // Personal Info
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsBanned { get; set; }

        // Business Info
        public string? BusinessName { get; set; }
        public string? CommercialRegistration { get; set; }
        public string? TaxNumber { get; set; }
        public string? BusinessAddress { get; set; }

        // Commission & Financials
        public decimal CommissionRate { get; set; } // نسبة العمولة (مثلاً 10%)
        public decimal TotalRevenue { get; set; }
        public decimal VendorEarnings { get; set; } // المبلغ اللي هياخده التاجر
        public decimal AdminEarnings { get; set; }  // المبلغ اللي هياخده الأدمن
        public decimal PaidToVendor { get; set; }   // المبلغ المدفوع فعلاً
        public decimal PendingPayment { get; set; } // المبلغ المستحق

        // Products & Sales Stats
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }

        // Top Selling Products
        public List<TopSellingProductDto> TopSellingProducts { get; set; } = new();

        // Order Breakdown
        public List<VendorOrderBreakdownDto> OrderBreakdown { get; set; } = new();
    }

    public class VendorOrderBreakdownDto
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal OrderTotal { get; set; }
        public decimal VendorShare { get; set; }
        public decimal AdminShare { get; set; }
        public bool IsPaidToVendor { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

    // ═══════════════════════════════════════════════
    // DELIVERY AGENT REPORT
    // ═══════════════════════════════════════════════
    public class DeliveryAgentReportDto
    {
        // Personal Info
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsBanned { get; set; }

        // Task Stats
        public int ActiveOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int TotalOrders { get; set; }

        // Cash Collection (COD - Cash on Delivery)
        public decimal TotalCashCollected { get; set; }
        public decimal CashSettled { get; set; }      // المبلغ المسلّم للأدمن
        public decimal CashPending { get; set; }      // المبلغ المعلق (لسه مش مسلّم)
        public DateTime? LastSettlementDate { get; set; }

        // Orders List
        public List<AgentOrderDto> Orders { get; set; } = new();
    }

    public class AgentOrderDto
    {
        public int VendorOrderId { get; set; }
        public string VendorOrderBarcode { get; set; } = string.Empty;
        public string ShipmentBarcode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public bool IsCashCollected { get; set; }
        public bool IsSettled { get; set; }
        public DateTime? SettlementDate { get; set; }
        public VendorOrderStatus Status { get; set; }
        public string StatusAr => Status switch
        {
            VendorOrderStatus.Delivered => "تم التوصيل",
            VendorOrderStatus.OutForDelivery => "في الطريق",
            VendorOrderStatus.PickedFromVendor => "تم الاستلام",
            _ => "قيد المعالجة"
        };
    }

    // ═══════════════════════════════════════════════
    // SHIPPING EMPLOYEE REPORT
    // ═══════════════════════════════════════════════
    public class ShippingEmployeeReportDto
    {
        // Personal Info
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsBanned { get; set; }

        // Warehouse Pickup Stats
        public int ActivePickups { get; set; }
        public int CompletedPickups { get; set; }
        public int TotalPickups { get; set; }

        // Cash Collection (من العملاء اللي جم المخزن)
        public decimal TotalCashCollected { get; set; }
        public decimal CashSettled { get; set; }
        public decimal CashPending { get; set; }
        public DateTime? LastSettlementDate { get; set; }

        // Pickups List
        public List<EmployeePickupDto> Pickups { get; set; } = new();
    }

    public class EmployeePickupDto
    {
        public int ShipmentId { get; set; }
        public string ShipmentBarcode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public bool IsCashCollected { get; set; }
        public bool IsSettled { get; set; }
        public DateTime? SettlementDate { get; set; }
        public ShipmentStatus Status { get; set; }
        public string StatusAr => Status switch
        {
            ShipmentStatus.Delivered => "تم التسليم",
            ShipmentStatus.ReadyForPickup => "جاهز للاستلام",
            _ => "قيد المعالجة"
        };
    }

    // ═══════════════════════════════════════════════
    // FINANCIAL OVERVIEW REPORT
    // ═══════════════════════════════════════════════
    public class FinancialReportDto
    {
        // Expected Revenue
        public decimal TotalExpectedRevenue { get; set; }
        public decimal AdminExpectedRevenue { get; set; }
        public decimal VendorsExpectedRevenue { get; set; }

        // Collected Revenue
        public decimal TotalCollectedRevenue { get; set; }
        public decimal AdminCollectedRevenue { get; set; }
        public decimal VendorsCollectedRevenue { get; set; }

        // Pending Settlement
        public decimal PendingFromDeliveryAgents { get; set; }
        public decimal PendingFromShippingEmployees { get; set; }
        public decimal PendingToVendors { get; set; }

        // Breakdown
        public List<FinancialBreakdownDto> Breakdown { get; set; } = new();
    }

    public class FinancialBreakdownDto
    {
        public string Source { get; set; } = string.Empty; // "Delivery Agent", "Shipping Employee", "Vendor"
        public string Name { get; set; } = string.Empty;
        public decimal Expected { get; set; }
        public decimal Collected { get; set; }
        public decimal Pending { get; set; }
    }

    // ═══════════════════════════════════════════════
    // SETTLEMENT DTO (لتسجيل تسليم الفلوس)
    // ═══════════════════════════════════════════════
    public class CreateSettlementDto
    {
        public string UserId { get; set; } = string.Empty; // ID المندوب أو الموظف
        public decimal Amount { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class SettlementDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime SettlementDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    // ═══════════════════════════════════════════════
    // UPDATE COMMISSION RATE DTO
    // ═══════════════════════════════════════════════
    public class UpdateCommissionRateDto
    {
        public decimal CommissionRate { get; set; } // 0-100 (percentage)
    }

    public class VendorListDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? BusinessName { get; set; }
        public decimal CommissionRate { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal PendingPayment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class DeliveryAgentListDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int ActiveOrders { get; set; }
        public int CompletedOrders { get; set; }
        public decimal CashPending { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ShippingEmployeeListDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public int ActivePickups { get; set; }
        public int CompletedPickups { get; set; }
        public decimal CashPending { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class VendorWithdrawalSummaryDto
    {
        public string VendorId { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? BusinessName { get; set; }
        public decimal TotalEarnings { get; set; }        // إجمالي الأرباح
        public decimal TotalWithdrawn { get; set; }       // إجمالي المسحوب
        public decimal AvailableForWithdrawal { get; set; } // المتاح للسحب
        public DateTime? LastWithdrawalDate { get; set; }
    }

    public class CreateVendorWithdrawalDto
    {
        public string VendorId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Notes { get; set; }
    }

    public class VendorWithdrawalHistoryDto
    {
        public int Id { get; set; }
        public string VendorId { get; set; } = string.Empty;
        public string VendorName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime WithdrawalDate { get; set; }
        public string? AdminName { get; set; }
        public string? Notes { get; set; }
    }
}
