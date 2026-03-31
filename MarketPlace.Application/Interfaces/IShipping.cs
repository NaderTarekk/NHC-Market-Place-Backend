using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs.MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;

namespace MarketPlace.Application.Interfaces
{
    public interface IShipping
    {
        // ==================== Shipment ====================
        Task<ApiResponse<ShipmentDetailsDto>> GetShipmentById(int id);
        Task<ApiResponse<ShipmentDetailsDto>> GetShipmentByBarcode(string barcode);
        Task<PagedResponse<List<ShipmentListDto>>> GetAllShipments(ShipmentFilterDto filter);
        Task<ApiResponse> UpdateShipmentStatus(int shipmentId, ShipmentStatus status);
        Task<ApiResponse> MarkReadyForPickup(int shipmentId);
        Task<ApiResponse> MarkShipmentDelivered(int shipmentId);

        // ==================== VendorOrder ====================
        Task<ApiResponse<VendorOrderDto>> GetVendorOrderById(int id);
        Task<ApiResponse<VendorOrderDto>> GetVendorOrderByBarcode(string barcode);
        Task<PagedResponse<List<VendorOrderDto>>> GetAllVendorOrders(VendorOrderFilterDto filter);
        Task<ApiResponse<List<VendorOrderDto>>> GetPendingVendorOrders();

        // ==================== Shipping Employee ====================
        Task<ApiResponse> AssignDeliveryAgent(AssignDeliveryAgentDto dto);
        Task<ApiResponse> BulkAssignDeliveryAgent(BulkAssignDto dto);
        Task<ApiResponse<List<DeliveryAgentDto>>> GetAvailableDeliveryAgents();

        // ==================== Delivery Agent ====================
        Task<ApiResponse<List<DeliveryAgentTaskDto>>> GetAgentTasks(string agentId);
        Task<ApiResponse> AgentHeadingToVendor(int vendorOrderId, string agentId);
        Task<ApiResponse> PickFromVendor(int vendorOrderId, string agentId);
        Task<ApiResponse> DeliverToWarehouse(int vendorOrderId, string agentId);
        Task<ApiResponse> DeliverToCustomer(int vendorOrderId, string agentId);

        // ==================== Vendor ====================
        Task<ApiResponse<List<VendorPendingOrderDto>>> GetVendorPendingOrders(string vendorId);
        Task<ApiResponse<List<VendorPendingOrderDto>>> GetVendorAllOrders(string vendorId);
        Task<ApiResponse> ConfirmHandoverToAgent(int vendorOrderId, string vendorId);

        // ==================== Barcode ====================
        Task<ApiResponse<object>> ScanBarcode(string barcode);

        Task<ApiResponse<AgentOrdersSummaryDto>> GetAgentOrdersSummary(string agentId);
    }
}
