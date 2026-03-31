using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProduct _product;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(IProduct product, IWebHostEnvironment environment)
        {
            _product = product;
            _environment = environment;
        }

        #region Public Endpoints

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ProductFilterDto filter)
        {
            var isAdmin = User.Identity?.IsAuthenticated == true && User.IsInRole("Admin");
            var result = await _product.GetAll(filter, isAdmin);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _product.GetById(id);
            if (!result.Success)
                return NotFound(result);

            // Increment view count
            await _product.IncrementViewCount(id);

            return Ok(result);
        }

        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetBySlug(string slug)
        {
            var result = await _product.GetBySlug(slug);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet("featured")]
        public async Task<IActionResult> GetFeatured([FromQuery] int count = 8)
        {
            var result = await _product.GetFeatured(count);
            return Ok(result);
        }

        [HttpGet("category/{categoryId:int}")]
        public async Task<IActionResult> GetByCategory(int categoryId, [FromQuery] int count = 8)
        {
            var result = await _product.GetByCategory(categoryId, count);
            return Ok(result);
        }

        [HttpGet("{id:int}/related")]
        public async Task<IActionResult> GetRelated(int id, [FromQuery] int count = 4)
        {
            var result = await _product.GetRelated(id, count);
            return Ok(result);
        }

        #endregion

        #region Vendor Endpoints

        [HttpPost]
        [Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var vendorId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _product.Create(dto, vendorId);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var userId = User.FindFirstValue("uid");
            var isAdmin = User.IsInRole("Admin");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _product.Update(id, dto, userId, isAdmin);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue("uid");
            var isAdmin = User.IsInRole("Admin");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _product.Delete(id, userId, isAdmin);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("my-products")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetMyProducts()
        {
            var vendorId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _product.GetVendorProducts(vendorId);
            return Ok(result);
        }

        #endregion

        #region Admin Endpoints

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateProductStatusDto dto)
        {
            var result = await _product.UpdateStatus(id, dto.Status);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPending([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _product.GetPendingProducts(page, pageSize);
            return Ok(result);
        }

        [HttpPost("upload-image")]
        [Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(ApiResponse.FailureResponse("لم يتم اختيار صورة"));

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var imageUrl = $"/uploads/products/{uniqueFileName}";
            return Ok(ApiResponse<string>.SuccessResponse(imageUrl));
        }

        [HttpGet("top-selling")]
        public async Task<IActionResult> GetTopSelling([FromQuery] int limit = 12)
        {
            var result = await _product.GetTopSelling(limit);
            return Ok(result);
        }
        #endregion
    }
}