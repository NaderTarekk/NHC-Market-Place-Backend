using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IVendorDashboard
    {
        Task<ApiResponse<VendorDashboardDto>> GetDashboard(string vendorId);
        Task<ApiResponse<List<VendorSalesReportDto>>> GetSalesReport(string vendorId, DateTime from, DateTime to);
        Task<PagedResponse<List<ProductListDto>>> GetVendorProducts(string vendorId, ProductFilterDto filter);
    }
}
