using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;

namespace MarketPlace.Application.Interfaces
{
    public interface IOrder
    {
        // Create
        Task<ApiResponse<OrderResponseDto>> CreateOrder(string userId, CreateOrderDto dto);

        Task<ApiResponse> UpdateVendorOrderStatus(int vendorOrderId, string vendorId, string status);
        // Read
        Task<ApiResponse<List<OrderListDto>>> GetUserOrders(string userId);
        Task<ApiResponse<OrderResponseDto>> GetOrderById(int id, string userId, bool isAdmin);
        Task<ApiResponse<List<OrderListDto>>> GetVendorOrders(string vendorId);
        Task<PagedResponse<List<OrderListDto>>> GetAllOrders(OrderFilterDto filter);
        Task<ApiResponse<List<OrderListDto>>> GetAgentOrders(string agentId);

        // ✅ Cancel - Updated with reason
        Task<ApiResponse> CancelOrder(int id, string userId, CancelOrderDto? dto = null);

        // Status Updates
        Task<ApiResponse<OrderResponseDto>> UpdateStatus(int id, OrderStatus status);
        Task<ApiResponse<OrderResponseDto>> AssignDeliveryAgent(int id, string agentId);
        Task<ApiResponse<OrderResponseDto>> UpdateDeliveryStatus(int id, string agentId, OrderStatus status);

        // ✅ NEW: Vendor Seen
        Task<ApiResponse> MarkAsVendorSeen(int orderId, string vendorId);

        // ✅ NEW: Delivery Failure
        Task<ApiResponse> ReportDeliveryFailure(string reporterId, ReportDeliveryFailureDto dto);
        Task<ApiResponse> SetCustomerDeliveryChoice(SetCustomerChoiceDto dto);
        Task<ApiResponse<List<DeliveryFailureDto>>> GetOrderDeliveryFailures(int orderId);

        //Task<PagedResponse<List<VendorOrderListDto>>> GetVendorOrdersPaginated(string vendorId, OrderFilterDto filter);
        Task<OrderResponseDto> GetOrderByNumberAsync(string orderNumber);

        Task<ApiResponse<List<DeliveryFailureDto>>> GetUnresolvedDeliveryFailures();
    }
}