using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IProfile
    {
        Task<ApiResponse<ProfileDto>> GetProfile(string userId);
        Task<ApiResponse> UpdateProfile(string userId, UpdateProfileDto dto);
        Task<ApiResponse<string>> UploadProfileImage(string userId, string imageUrl);
        Task<ApiResponse<ProfileStatsDto>> GetStats(string userId);
    }
}
