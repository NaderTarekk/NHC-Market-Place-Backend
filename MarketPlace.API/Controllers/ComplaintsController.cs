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
    public class ComplaintsController : ControllerBase
    {
        private readonly IComplaintService _complaintService;

        public ComplaintsController(IComplaintService complaintService)
        {
            _complaintService = complaintService;
        }

        // Customer Endpoints
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateComplaint([FromBody] CreateComplaintDto dto)
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var complaint = await _complaintService.CreateComplaintAsync(customerId, dto);
            return Ok(new { message = "تم إرسال الشكوى بنجاح", data = complaint });
        }

        [HttpGet("my-complaints")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyComplaints()
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var complaints = await _complaintService.GetCustomerComplaintsAsync(customerId);
            return Ok(complaints);
        }

        // Admin Endpoints
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllComplaints()
        {
            var complaints = await _complaintService.GetAllComplaintsAsync();
            return Ok(complaints);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetComplaint(int id)
        {
            var complaint = await _complaintService.GetComplaintByIdAsync(id);
            if (complaint == null)
                return NotFound(new { message = "الشكوى غير موجودة" });

            return Ok(complaint);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateComplaintStatus(int id, [FromBody] UpdateComplaintStatusDto dto)
        {
            var result = await _complaintService.UpdateComplaintStatusAsync(id, dto);
            if (!result)
                return NotFound(new { message = "الشكوى غير موجودة" });

            return Ok(new { message = "تم تحديث حالة الشكوى بنجاح" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteComplaint(int id)
        {
            var result = await _complaintService.DeleteComplaintAsync(id);
            if (!result)
                return NotFound(new { message = "الشكوى غير موجودة" });

            return Ok(new { message = "تم حذف الشكوى بنجاح" });
        }

        // Brand Blocking Endpoints
        [HttpPost("block-brand")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> BlockBrand([FromBody] BlockBrandDto dto)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _complaintService.BlockBrandAsync(dto, adminId);

            if (!result)
                return BadRequest(new { message = "البراند محظور بالفعل" });

            return Ok(new { message = "تم حظر البراند بنجاح" });
        }

        [HttpPost("unblock-brand/{brandId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UnblockBrand(int brandId)
        {
            var result = await _complaintService.UnblockBrandAsync(brandId);
            if (!result)
                return NotFound(new { message = "البراند غير محظور" });

            return Ok(new { message = "تم إلغاء حظر البراند بنجاح" });
        }

        [HttpGet("blocked-brands")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetBlockedBrands()
        {
            var blockedBrands = await _complaintService.GetBlockedBrandsAsync();
            return Ok(blockedBrands);
        }

        [HttpGet("is-brand-blocked/{brandId}")]
        public async Task<IActionResult> IsBrandBlocked(int brandId)
        {
            var isBlocked = await _complaintService.IsBrandBlockedAsync(brandId);
            return Ok(new { isBlocked });
        }

    }
}
