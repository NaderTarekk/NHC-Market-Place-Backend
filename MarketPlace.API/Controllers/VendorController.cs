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
    [Authorize(Roles = "Vendor,Admin")]
    public class VendorController : ControllerBase
    {
        private readonly IVendorDashboard _vendorDashboard;
        private readonly IProduct _product;
        private readonly IWebHostEnvironment _environment;

        public VendorController(
            IVendorDashboard vendorDashboard,
            IProduct product,
            IWebHostEnvironment environment)
        {
            _vendorDashboard = vendorDashboard;
            _product = product;
            _environment = environment;
        }

        private string? GetVendorId() => User.FindFirstValue("uid");

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var vendorId = GetVendorId();
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _vendorDashboard.GetDashboard(vendorId);
            return Ok(result);
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetMyProducts([FromQuery] ProductFilterDto filter)
        {
            var vendorId = GetVendorId();
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _vendorDashboard.GetVendorProducts(vendorId, filter);
            return Ok(result);
        }

        [HttpGet("sales-report")]
        public async Task<IActionResult> GetSalesReport([FromQuery] DateTime? from, [FromQuery] DateTime? to)
        {
            var vendorId = GetVendorId();
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var fromDate = from ?? DateTime.UtcNow.AddDays(-30);
            var toDate = to ?? DateTime.UtcNow;

            var result = await _vendorDashboard.GetSalesReport(vendorId, fromDate, toDate);
            return Ok(result);
        }

        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var vendorId = GetVendorId();
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _product.Create(dto, vendorId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("products/{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var vendorId = GetVendorId();
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _product.Update(id, dto, vendorId, false);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("products/{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var vendorId = GetVendorId();
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _product.Delete(id, vendorId, false);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("upload-image")]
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
    }
}