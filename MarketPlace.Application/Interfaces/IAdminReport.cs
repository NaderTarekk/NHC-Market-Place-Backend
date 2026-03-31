using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IAdminReport
    {
        // Dashboard
        Task<ApiResponse<AdminDashboardDto>> GetDashboard();

        // Users Management
        Task<PagedResponse<List<AdminUserDto>>> GetUsers(UserFilterDto filter);
        Task<ApiResponse<AdminUserDto>> GetUserById(string userId);
        Task<ApiResponse> UpdateUser(string userId, UpdateUserDto dto);
        Task<ApiResponse> BanUser(string userId, BanUserDto dto);
        Task<ApiResponse> UnbanUser(string userId);
        Task<ApiResponse> DeleteUser(string userId);
        Task<ApiResponse> ChangeUserRole(string userId, string newRole);

        // Sales Report
        Task<ApiResponse<SalesReportSummaryDto>> GetSalesReport(SalesReportFilterDto filter);

        // Inventory Report
        Task<ApiResponse<InventoryReportDto>> GetInventoryReport();

        // Export
        Task<byte[]> ExportUsersToExcel(UserFilterDto filter);
        Task<byte[]> ExportSalesReportToExcel(SalesReportFilterDto filter);

        // ✅ VENDORS MANAGEMENT
        Task<ApiResponse<List<VendorListDto>>> GetVendorsList();
        Task<ApiResponse<VendorDetailedReportDto>> GetVendorDetails(string vendorId);
        Task<ApiResponse> UpdateVendorCommissionRate(string vendorId, decimal commissionRate);

        // ✅ DELIVERY AGENTS MANAGEMENT
        Task<ApiResponse<List<DeliveryAgentListDto>>> GetDeliveryAgentsList();
        Task<ApiResponse<DeliveryAgentReportDto>> GetDeliveryAgentDetails(string agentId);
        Task<ApiResponse> MarkAgentCashAsCollected(int vendorOrderId);
        Task<ApiResponse> SettleAgentCash(string agentId, decimal amount, string notes);

        // ✅ SHIPPING EMPLOYEES MANAGEMENT
        Task<ApiResponse<List<ShippingEmployeeListDto>>> GetShippingEmployeesList();
        Task<ApiResponse<ShippingEmployeeReportDto>> GetShippingEmployeeDetails(string employeeId);
        Task<ApiResponse> MarkShipmentCashAsCollected(int shipmentId);
        Task<ApiResponse> SettleEmployeeCash(string employeeId, decimal amount, string notes);

        // ✅ FINANCIAL REPORTS
        Task<ApiResponse<FinancialReportDto>> GetFinancialReport();
        Task<ApiResponse<List<SettlementDto>>> GetSettlementHistory(string? userId = null);

        Task<ApiResponse<List<VendorWithdrawalSummaryDto>>> GetVendorWithdrawalsSummary();
        Task<ApiResponse> CreateVendorWithdrawal(CreateVendorWithdrawalDto dto, string adminId);
        Task<ApiResponse<List<VendorWithdrawalHistoryDto>>> GetVendorWithdrawalHistory(string? vendorId = null);

        Task<ApiResponse<VendorPrintReportDto>> GetVendorPrintReport(string vendorId, VendorReportFilterDto filter);
    }
}