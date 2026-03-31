using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IWarehouse
    {
        // Shelves
        Task<ApiResponse<List<ShelfDto>>> GetAllShelves();
        Task<ApiResponse<ShelfDto>> GetShelfById(int id);
        Task<ApiResponse<ShelfDto>> CreateShelf(CreateShelfDto dto);
        Task<ApiResponse> DeleteShelf(int id);

        // Warehouse Orders
        Task<ApiResponse<List<WarehouseOrderDto>>> GetWarehouseOrders();
        Task<ApiResponse<WarehouseOrderDto>> GetWarehouseOrderByQR(string qrCode);
        Task<ApiResponse> StoreOrderInShelf(StoreOrderInShelfDto dto, string userId);
        Task<ApiResponse> MarkAsPickedUp(PickupOrderDto dto, string userId);

        // Customer Orders
        Task<ApiResponse<CustomerOrdersDto>> GetCustomerOrdersByQR(string customerQRCode);

        // Search
        Task<ApiResponse<List<WarehouseOrderDto>>> SearchWarehouse(SearchWarehouseDto dto);
    }
}