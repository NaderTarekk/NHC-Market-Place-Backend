using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersController : ControllerBase
    {
        private readonly IBanner _bannerRepo;
        private readonly IWebHostEnvironment _env;

        public BannersController(IBanner bannerRepo, IWebHostEnvironment env)
        {
            _bannerRepo = bannerRepo;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = true)
        {
            var result = await _bannerRepo.GetAll(activeOnly);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _bannerRepo.GetById(id);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] CreateBannerDto dto, IFormFile? image)
        {
            try
            {
                string imageUrl = "";

                if (image != null && image.Length > 0)
                {
                    var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    var uploadsFolder = Path.Combine(webRoot, "uploads", "banners");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    imageUrl = $"/uploads/banners/{fileName}";
                }

                var result = await _bannerRepo.Create(dto, imageUrl);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message, innerError = ex.InnerException?.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateBannerDto dto, IFormFile? image)
        {
            string? newImageUrl = null;

            if (image != null && image.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "banners");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                newImageUrl = $"/uploads/banners/{fileName}";
            }

            var result = await _bannerRepo.Update(id, dto, newImageUrl);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _bannerRepo.Delete(id);
            return Ok(result);
        }

        [HttpPost("reorder")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reorder([FromBody] List<int> bannerIds)
        {
            var result = await _bannerRepo.Reorder(bannerIds);
            return Ok(result);
        }

        [HttpPatch("{id}/toggle")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Toggle(int id)
        {
            var banner = await _bannerRepo.GetById(id);
            if (!banner.Success)
                return Ok(banner);

            var result = await _bannerRepo.Update(id, new UpdateBannerDto { IsActive = !banner.Data.IsActive });
            return Ok(result);
        }
    }
}