using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IBrand
    {
        Task<ApiResponse<List<BrandResponseDto>>> GetAll(bool? isActive = null);
        Task<ApiResponse<BrandResponseDto>> GetById(int id);
        Task<ApiResponse<BrandResponseDto>> Create(CreateBrandDto dto);
        Task<ApiResponse<BrandResponseDto>> Update(int id, UpdateBrandDto dto);
        Task<ApiResponse> Delete(int id);
    }
}
