using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface ICart
    {
        Task<ApiResponse<CartResponseDto>> GetUserCart(string userId);
        Task<ApiResponse<CartResponseDto>> AddItem(string userId, AddCartItemDto dto);
        Task<ApiResponse<CartResponseDto>> UpdateQuantity(string userId, int productId, int quantity);
        Task<ApiResponse> RemoveItem(string userId, int productId);
        Task<ApiResponse> ClearCart(string userId);
    }
}
