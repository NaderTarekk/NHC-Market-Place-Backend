using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IBanner
    {
        Task<ApiResponse<List<BannerDto>>> GetAll(bool activeOnly = false);
        Task<ApiResponse<BannerDto>> GetById(int id);
        Task<ApiResponse<BannerDto>> Create(CreateBannerDto dto, string imageUrl);
        Task<ApiResponse<BannerDto>> Update(int id, UpdateBannerDto dto, string? newImageUrl = null);
        Task<ApiResponse> Delete(int id);
        Task<ApiResponse> Reorder(List<int> bannerIds);
    }
}
