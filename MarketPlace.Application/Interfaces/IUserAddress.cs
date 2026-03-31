using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IUserAddress
    {
        Task<ApiResponse<List<UserAddressDto>>> GetUserAddresses(string userId);
        Task<ApiResponse<UserAddressDto>> GetAddressById(string userId, int addressId);
        Task<ApiResponse<UserAddressDto>> CreateAddress(string userId, CreateAddressDto dto);
        Task<ApiResponse> UpdateAddress(string userId, int addressId, UpdateAddressDto dto);
        Task<ApiResponse> DeleteAddress(string userId, int addressId);
        Task<ApiResponse> SetDefaultAddress(string userId, int addressId);
    }
}
