// API/Controllers/BrandsController.cs

using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IBrand _brand;

        public BrandsController(IBrand brand, IWebHostEnvironment environment)
        {
            _brand = brand;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool? isActive)
        {
            var result = await _brand.GetAll(isActive);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _brand.GetById(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] CreateBrandWithImageDto dto)
        {
            string? logoUrl = null;

            if (dto.Logo != null)
            {
                logoUrl = await SaveImageAsync(dto.Logo, "brands");
                if (logoUrl == null)
                    return BadRequest(new { Success = false, Message = "فشل في رفع الصورة" });
            }

            var createDto = new CreateBrandDto
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                Logo = logoUrl
            };

            var result = await _brand.Create(createDto);
            if (!result.Success)
            {
                // Delete uploaded image if creation failed
                if (logoUrl != null)
                    DeleteImage(logoUrl);
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateBrandWithImageDto dto)
        {
            // Get existing brand to check old logo
            var existing = await _brand.GetById(id);
            if (!existing.Success)
                return NotFound(existing);

            string? newLogoUrl = null;

            if (dto.Logo != null)
            {
                newLogoUrl = await SaveImageAsync(dto.Logo, "brands");
                if (newLogoUrl == null)
                    return BadRequest(new { Success = false, Message = "فشل في رفع الصورة" });
            }

            var updateDto = new UpdateBrandDto
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                Logo = newLogoUrl ?? (dto.RemoveLogo ? "" : null),
                IsActive = dto.IsActive
            };

            var result = await _brand.Update(id, updateDto);
            if (!result.Success)
            {
                if (newLogoUrl != null)
                    DeleteImage(newLogoUrl);
                return BadRequest(result);
            }

            // Delete old logo if new one uploaded or logo removed
            if ((newLogoUrl != null || dto.RemoveLogo) && !string.IsNullOrEmpty(existing.Data?.Logo))
            {
                DeleteImage(existing.Data.Logo);
            }

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            // Get brand to delete its image
            var existing = await _brand.GetById(id);

            var result = await _brand.Delete(id);
            if (!result.Success)
                return BadRequest(result);

            // Delete image after successful deletion
            if (existing.Success && !string.IsNullOrEmpty(existing.Data?.Logo))
            {
                DeleteImage(existing.Data.Logo);
            }

            return Ok(result);
        }

        #region Image Helpers

        private async Task<string?> SaveImageAsync(IFormFile image, string folder)
        {
            try
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", folder);
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                return $"/uploads/{folder}/{uniqueFileName}";
            }
            catch
            {
                return null;
            }
        }

        private void DeleteImage(string imageUrl)
        {
            try
            {
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    var filePath = Path.Combine(_environment.WebRootPath, imageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting image: {ex.Message}");
            }
        }

        #endregion
    }
}