using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;

namespace MarketPlace.Application.Interfaces
{
    public interface IProduct
    {
        // Read
        Task<ApiResponse<ProductResponseDto>> GetById(int id);
        Task<ApiResponse<ProductResponseDto>> GetBySlug(string slug);
        Task<PagedResponse<List<ProductListDto>>> GetAll(ProductFilterDto filter, bool isAdmin = false);
        Task<ApiResponse<List<ProductListDto>>> GetFeatured(int count = 8);
        Task<ApiResponse<List<ProductListDto>>> GetByCategory(int categoryId, int count = 8);
        Task<ApiResponse<List<ProductListDto>>> GetRelated(int productId, int count = 4);
        Task<ApiResponse<List<ProductListDto>>> GetVendorProducts(string vendorId);

        // Write
        Task<ApiResponse<ProductResponseDto>> Create(CreateProductDto dto, string vendorId);
        Task<ApiResponse<ProductResponseDto>> Update(int id, UpdateProductDto dto, string userId, bool isAdmin);
        Task<ApiResponse> Delete(int id, string userId, bool isAdmin);

        // Admin
        Task<ApiResponse<ProductResponseDto>> UpdateStatus(int id, ProductStatus status);
        Task<PagedResponse<List<ProductListDto>>> GetPendingProducts(int page = 1, int pageSize = 10);

        // Stats
        Task<ApiResponse> IncrementViewCount(int id);

        Task<ApiResponse<List<ProductListDto>>> GetTopSelling(int limit = 12);
    }
}
