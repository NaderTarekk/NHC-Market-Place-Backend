using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IPromoCode
    {
        Task<ApiResponse<List<PromoCodeDto>>> GetAll();
        Task<ApiResponse<PromoCodeDto>> GetById(int id);
        Task<ApiResponse<PromoCodeDto>> Create(CreatePromoCodeDto dto);
        Task<ApiResponse<PromoCodeDto>> Update(int id, UpdatePromoCodeDto dto);
        Task<ApiResponse> Delete(int id);
        Task<ApiResponse<PromoCodeValidationResult>> ValidateCode(string code, decimal orderAmount, string userId);
        Task<ApiResponse> UseCode(string code, string userId, int orderId, decimal discountAmount);
    }
}
