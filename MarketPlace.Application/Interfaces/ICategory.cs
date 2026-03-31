using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface ICategory
    {
        Task<PagedResponse<List<CategoryResponseDto>>> GetAll(CategoryFilterParams filterParams);
        Task<ApiResponse<CategoryResponseDto>> GetById(int id);
        Task<ApiResponse<CategoryResponseDto>> Create(CreateCategoryDto dto);
        Task<ApiResponse<CategoryResponseDto>> Update(int id, UpdateCategoryDto dto);
        Task<ApiResponse> Delete(int id);
        Task<ApiResponse<List<CategoryResponseDto>>> GetHierarchy();
    }
}
