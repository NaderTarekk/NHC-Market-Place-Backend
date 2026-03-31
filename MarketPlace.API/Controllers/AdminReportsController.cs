using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminReportsController : ControllerBase
    {
        private readonly IAdminReport _adminReport;
        private readonly IAuth _auth;

        public AdminReportsController(IAdminReport adminReport, IAuth auth)
        {
            _adminReport = adminReport;
            _auth = auth;
        }

        //[HttpGet("dashboard")]
        //public async Task<IActionResult> SendWhatApp([FromBody] string message)
        //{
        //    TwilioClient.Init(Setting.APIKEY)
        //    return Ok(result);
        //}


        // Dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _adminReport.GetDashboard();
            return Ok(result);
        }

        // Users
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers([FromQuery] UserFilterDto filter)
        {
            var result = await _adminReport.GetUsers(filter);
            return Ok(result);
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var result = await _adminReport.GetUserById(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UpdateUserDto dto)
        {
            var result = await _adminReport.UpdateUser(id, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("users/{id}/ban")]
        public async Task<IActionResult> BanUser(string id, [FromBody] BanUserDto dto)
        {
            var result = await _adminReport.BanUser(id, dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("users/{id}/unban")]
        public async Task<IActionResult> UnbanUser(string id)
        {
            var result = await _adminReport.UnbanUser(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _adminReport.DeleteUser(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> ChangeRole(string id, [FromBody] ChangeRoleDto dto)
        {
            var result = await _adminReport.ChangeUserRole(id, dto.Role);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        // Sales Report
        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesReport([FromQuery] SalesReportFilterDto filter)
        {
            var result = await _adminReport.GetSalesReport(filter);
            return Ok(result);
        }

        // Inventory Report
        [HttpGet("inventory")]
        public async Task<IActionResult> GetInventoryReport()
        {
            var result = await _adminReport.GetInventoryReport();
            return Ok(result);
        }

        // ✅ عرض طلبات الترقية المعلقة
        [HttpGet("pending-vendor-requests")]
        public async Task<IActionResult> GetPendingVendorRequests()
        {
            var result = await _auth.GetPendingVendorRequests();
            return Ok(result);
        }

        // ✅ قبول طلب الترقية
        [HttpPost("approve-vendor/{userId}")]
        public async Task<IActionResult> ApproveVendorUpgrade(string userId)
        {
            var result = await _auth.ApproveVendorUpgrade(userId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ✅ رفض طلب الترقية
        [HttpPost("reject-vendor/{userId}")]
        public async Task<IActionResult> RejectVendorUpgrade(string userId)
        {
            var result = await _auth.RejectVendorUpgrade(userId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // MarketPlace.API/Controllers/AdminReportsController.cs
        // ✅ أضف الـ Endpoints دي للـ Controller الموجود

        // ═══════════════════════════════════════════════
        // VENDORS ENDPOINTS
        // ═══════════════════════════════════════════════
        [HttpGet("vendors")]
        public async Task<IActionResult> GetVendorsList()
        {
            var result = await _adminReport.GetVendorsList();
            return Ok(result);
        }

        [HttpGet("vendors/{id}")]
        public async Task<IActionResult> GetVendorDetails(string id)
        {
            var result = await _adminReport.GetVendorDetails(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPut("vendors/{id}/commission")]
        public async Task<IActionResult> UpdateCommissionRate(string id, [FromBody] UpdateCommissionRateDto dto)
        {
            var result = await _adminReport.UpdateVendorCommissionRate(id, dto.CommissionRate);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        // ═══════════════════════════════════════════════
        // DELIVERY AGENTS ENDPOINTS
        // ═══════════════════════════════════════════════
        [HttpGet("delivery-agents")]
        public async Task<IActionResult> GetDeliveryAgentsList()
        {
            var result = await _adminReport.GetDeliveryAgentsList();
            return Ok(result);
        }

        [HttpGet("delivery-agents/{id}")]
        public async Task<IActionResult> GetDeliveryAgentDetails(string id)
        {
            var result = await _adminReport.GetDeliveryAgentDetails(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("delivery-agents/cash-collected/{vendorOrderId}")]
        public async Task<IActionResult> MarkAgentCashCollected(int vendorOrderId)
        {
            var result = await _adminReport.MarkAgentCashAsCollected(vendorOrderId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("delivery-agents/{id}/settle")]
        public async Task<IActionResult> SettleAgentCash(string id, [FromBody] CreateSettlementDto dto)
        {
            var result = await _adminReport.SettleAgentCash(id, dto.Amount, dto.Notes);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        // ═══════════════════════════════════════════════
        // SHIPPING EMPLOYEES ENDPOINTS
        // ═══════════════════════════════════════════════
        [HttpGet("shipping-employees")]
        public async Task<IActionResult> GetShippingEmployeesList()
        {
            var result = await _adminReport.GetShippingEmployeesList();
            return Ok(result);
        }

        [HttpGet("shipping-employees/{id}")]
        public async Task<IActionResult> GetShippingEmployeeDetails(string id)
        {
            var result = await _adminReport.GetShippingEmployeeDetails(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPost("shipping-employees/cash-collected/{shipmentId}")]
        public async Task<IActionResult> MarkShipmentCashCollected(int shipmentId)
        {
            var result = await _adminReport.MarkShipmentCashAsCollected(shipmentId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("shipping-employees/{id}/settle")]
        public async Task<IActionResult> SettleEmployeeCash(string id, [FromBody] CreateSettlementDto dto)
        {
            var result = await _adminReport.SettleEmployeeCash(id, dto.Amount, dto.Notes);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        // ═══════════════════════════════════════════════
        // FINANCIAL REPORTS ENDPOINTS
        // ═══════════════════════════════════════════════
        [HttpGet("financial-report")]
        public async Task<IActionResult> GetFinancialReport()
        {
            var result = await _adminReport.GetFinancialReport();
            return Ok(result);
        }

        [HttpGet("settlements")]
        public async Task<IActionResult> GetSettlementHistory([FromQuery] string? userId = null)
        {
            var result = await _adminReport.GetSettlementHistory(userId);
            return Ok(result);
        }

        [HttpGet("vendor-withdrawals/summary")]
        public async Task<IActionResult> GetVendorWithdrawalsSummary()
        {
            var result = await _adminReport.GetVendorWithdrawalsSummary();
            return Ok(result);
        }

        [HttpPost("vendor-withdrawals")]
        public async Task<IActionResult> CreateVendorWithdrawal([FromBody] CreateVendorWithdrawalDto dto)
        {
            // ✅ الحصول على الأدمن الحالي
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var result = await _adminReport.CreateVendorWithdrawal(dto, adminId ?? "");
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("vendor-withdrawals/history")]
        public async Task<IActionResult> GetVendorWithdrawalHistory([FromQuery] string? vendorId = null)
        {
            var result = await _adminReport.GetVendorWithdrawalHistory(vendorId);
            return Ok(result);
        }

        [HttpGet("vendors/{id}/print-report")]
        public async Task<IActionResult> GetVendorPrintReport(string id, [FromQuery] VendorReportFilterDto filter)
        {
            var result = await _adminReport.GetVendorPrintReport(id, filter);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }
    }

    public class ChangeRoleDto
    {
        public string Role { get; set; } = string.Empty;
    }
}
