using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategory _category;
        private readonly IWebHostEnvironment _environment;

        public CategoriesController(ICategory category, IWebHostEnvironment environment)
        {
            _category = category;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] CategoryFilterParams filterParams)
        {
            var result = await _category.GetAll(filterParams);
            return Ok(result);
        }

        // 🆕 جلب الهرم الكامل (للـ Catalog و Dropdowns)
        [AllowAnonymous]
        [HttpGet("hierarchy")]
        public async Task<IActionResult> GetHierarchy()
        {
            var result = await _category.GetHierarchy();
            return Ok(result);
        }

        // 🆕 جلب الأصناف الرئيسية فقط
        [AllowAnonymous]
        [HttpGet("parents")]
        public async Task<IActionResult> GetParents()
        {
            var filterParams = new CategoryFilterParams { ParentOnly = true, PageSize = 100 };
            var result = await _category.GetAll(filterParams);
            return Ok(result);
        }

        // 🆕 جلب الأصناف الفرعية لصنف معين
        [AllowAnonymous]
        [HttpGet("{parentId}/children")]
        public async Task<IActionResult> GetChildren(int parentId)
        {
            var filterParams = new CategoryFilterParams { ParentId = parentId, PageSize = 100 };
            var result = await _category.GetAll(filterParams);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _category.GetById(id);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            var result = await _category.Create(dto);
            if (!result.Success)
                return BadRequest(result);
            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
        {
            var result = await _category.Update(id, dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _category.Delete(id);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("upload-image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse.FailureResponse("لم يتم اختيار صورة"));

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return BadRequest(ApiResponse.FailureResponse("نوع الملف غير مدعوم"));

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
                return BadRequest(ApiResponse.FailureResponse("حجم الملف كبير جداً (الحد الأقصى 5MB)"));

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "categories");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var imageUrl = $"/uploads/categories/{uniqueFileName}";
            return Ok(ApiResponse<string>.SuccessResponse(imageUrl, "تم رفع الصورة بنجاح"));
        }
    }
}