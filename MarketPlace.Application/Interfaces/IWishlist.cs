using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IWishlist
    {
        Task<ApiResponse<List<WishlistItemDto>>> GetUserWishlist(string userId);
        Task<ApiResponse> AddItem(string userId, int productId);
        Task<ApiResponse> RemoveItem(string userId, int productId);
        Task<ApiResponse> Toggle(string userId, int productId);
        Task<ApiResponse<bool>> IsInWishlist(string userId, int productId);
    }
}
