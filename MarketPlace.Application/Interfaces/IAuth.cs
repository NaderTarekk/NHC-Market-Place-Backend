using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Application.Interfaces
{
    public interface IAuth
    {
        Task<ResponseMessage> Register(RegisterDto request);
        Task<ResponseMessage> Login(LoginDto request);
        Task<object> RefreshTokenAsync(string id);
        Task<ApiResponseOnly> ForgotPassword(string email);
        Task<ResponseMessage> ResetPassword(string email, string token, string newPassword);
        Task<ResponseMessage> VerifyResetCode(string email, string code);
        Task<ResponseMessage> GoogleLogin(string googleToken);
        Task<ResponseMessage> CompleteGoogleProfile(CompleteGoogleProfileDto request);
        Task<ResponseMessage> UpgradeToVendor(string userId, UpgradeToVendorDto request);
        Task<ApiResponseOnly> ApproveVendorUpgrade(string userId);
        Task<ApiResponseOnly> RejectVendorUpgrade(string userId);
        Task<object> GetPendingVendorRequests();
    }
}
