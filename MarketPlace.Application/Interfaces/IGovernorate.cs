using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IGovernorate
    {
        Task<ApiResponse<List<GovernorateDto>>> GetAll(bool activeOnly = false);
        Task<ApiResponse<GovernorateDto>> GetById(int id);
        Task<ApiResponse<GovernorateDto>> Create(CreateGovernorateDto dto);
        Task<ApiResponse<GovernorateDto>> Update(int id, UpdateGovernorateDto dto);
        Task<ApiResponse> Delete(int id);
        Task<ApiResponse<decimal>> GetShippingCost(int governorateId);
    }
}