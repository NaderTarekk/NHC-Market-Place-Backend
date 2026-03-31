using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IReview
    {
        Task<PagedResponse<List<ReviewResponseDto>>> GetAll(ReviewFilterParams filterParams);
        Task<ApiResponse<List<ReviewResponseDto>>> GetProductReviews(int productId);
        Task<ApiResponse<ReviewResponseDto>> Create(CreateReviewDto dto, string userId);
        Task<ApiResponse<ReviewResponseDto>> Update(int id, UpdateReviewDto dto, string userId);
        Task<ApiResponse> Delete(int id, string userId, bool isAdmin);
        Task<ApiResponse<ReviewResponseDto>> Approve(int id);
        Task<ApiResponse<ReviewResponseDto>> Reject(int id);
        Task<PagedResponse<List<ReviewResponseDto>>> GetPendingReviews(int page = 1, int pageSize = 10);
        Task<ApiResponse<List<ReviewResponseDto>>> GetUserReviews(string userId);
    }
}
