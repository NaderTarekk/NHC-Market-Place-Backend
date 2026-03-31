using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuth _auth;

        public AuthController(IAuth auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto request)
        {
            var result = await _auth.Register(request);
            if (!result.success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            var result = await _auth.Login(request);
            return Ok(result);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            var result = await _auth.ForgotPassword(dto.Email);
            //if (!result.Success)
            //    return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("verify-reset-code")]
        public async Task<IActionResult> VerifyResetCode(VerifyResetCodeDto dto)
        {
            var result = await _auth.VerifyResetCode(dto.Email, dto.Code);
            if (!result.success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            var result = await _auth.ResetPassword(dto.Email, dto.Token, dto.NewPassword);
            if (!result.success)
                return BadRequest(result);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var userId = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _auth.RefreshTokenAsync(userId);
            return Ok(result);
        }

        // integrate with google
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto request)
        {
            var result = await _auth.GoogleLogin(request.Token);
            if (!result.success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("complete-google-profile")]
        public async Task<IActionResult> CompleteGoogleProfile([FromBody] CompleteGoogleProfileDto request)
        {
            var result = await _auth.CompleteGoogleProfile(request);
            if (!result.success)
                return BadRequest(result);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("upgrade-to-vendor")]
        public async Task<IActionResult> UpgradeToVendor([FromBody] UpgradeToVendorDto request)
        {
            var userId = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _auth.UpgradeToVendor(userId, request);
            if (!result.success)
                return BadRequest(result);
            return Ok(result);
        }
    }
}