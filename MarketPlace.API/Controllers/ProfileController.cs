using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfile _profile;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(IProfile profile, IWebHostEnvironment environment)
        {
            _profile = profile;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _profile.GetProfile(userId);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto? dto)
        {
            try
            {
                var userId = User.FindFirstValue("uid");
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(ApiResponse.FailureResponse("User not authenticated"));

                if (dto == null)
                    return BadRequest(ApiResponse.FailureResponse("Invalid request body"));

                var result = await _profile.UpdateProfile(userId, dto);
                if (!result.Success)
                    return BadRequest(result);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse.FailureResponse($"Error: {ex.Message}"));
            }
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _profile.GetStats(userId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadProfileImage(IFormFile file)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse.FailureResponse("لم يتم اختيار صورة"));

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return BadRequest(ApiResponse.FailureResponse("نوع الملف غير مدعوم"));

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(ApiResponse.FailureResponse("حجم الملف كبير جداً (الحد الأقصى 5 ميجا)"));

            // Create uploads folder
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
            Directory.CreateDirectory(uploadsFolder);

            // Generate unique filename
            var uniqueFileName = $"{userId}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var imageUrl = $"/uploads/profiles/{uniqueFileName}";

            // Update profile image in database
            var result = await _profile.UploadProfileImage(userId, imageUrl);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
