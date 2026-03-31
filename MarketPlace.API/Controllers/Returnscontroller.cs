using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReturnsController : ControllerBase
    {
        private readonly IReturnService _returnService;

        public ReturnsController(IReturnService returnService)
        {
            _returnService = returnService;
        }

        private string GetUserId() => User.FindFirstValue("uid") ?? "";

        #region Customer Endpoints

        /// <summary>
        /// العميل يطلب إرجاع منتجات
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateReturnRequest([FromBody] CreateReturnRequestDto dto)
        {
            var customerId = GetUserId();
            var result = await _returnService.CreateReturnRequest(customerId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// العميل يشوف طلبات الإرجاع بتاعته
        /// </summary>
        [HttpGet("my-returns")]
        public async Task<IActionResult> GetMyReturns()
        {
            var customerId = GetUserId();
            var result = await _returnService.GetCustomerReturns(customerId);
            return Ok(result);
        }

        /// <summary>
        /// تفاصيل طلب إرجاع
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReturnDetails(int id)
        {
            var userId = GetUserId();
            var result = await _returnService.GetReturnDetails(id, userId);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>
        /// العميل يلغي طلب الإرجاع
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelReturn(int id)
        {
            var customerId = GetUserId();
            var result = await _returnService.CancelReturnRequest(id, customerId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// العميل يختار طريقة الاسترداد
        /// </summary>
        [HttpPatch("{id}/refund-method")]
        public async Task<IActionResult> SelectRefundMethod(int id, [FromBody] RefundMethod method)
        {
            var customerId = GetUserId();
            var result = await _returnService.SelectRefundMethod(id, customerId, method);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// التحقق إذا كان الطلب يمكن إرجاعه
        /// </summary>
        [HttpGet("can-return/{orderId}")]
        public async Task<IActionResult> CanOrderBeReturned(int orderId)
        {
            var customerId = GetUserId();
            var result = await _returnService.CanOrderBeReturned(orderId, customerId);
            return Ok(result);
        }

        #endregion

        #region Vendor Endpoints

        /// <summary>
        /// التاجر يشوف طلبات الإرجاع
        /// </summary>
        [HttpGet("vendor")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetVendorReturns([FromQuery] ReturnStatus? status)
        {
            var vendorId = GetUserId();
            var result = await _returnService.GetVendorReturns(vendorId, status);
            return Ok(result);
        }

        /// <summary>
        /// التاجر يوافق أو يرفض طلب الإرجاع
        /// </summary>
        [HttpPost("vendor/respond")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> VendorRespond([FromBody] VendorReturnResponseDto dto)
        {
            var vendorId = GetUserId();
            var result = await _returnService.VendorRespondToReturn(vendorId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// إحصائيات المرتجعات للتاجر
        /// </summary>
        [HttpGet("vendor/statistics")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetVendorStatistics()
        {
            var vendorId = GetUserId();
            var result = await _returnService.GetVendorReturnStatistics(vendorId);
            return Ok(result);
        }

        #endregion

        #region Admin Endpoints

        /// <summary>
        /// الأدمن يشوف كل طلبات الإرجاع
        /// </summary>
        [HttpGet("admin")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> GetAllReturns([FromQuery] ReturnFilterDto filter)
        {
            var result = await _returnService.GetAllReturns(filter);
            return Ok(result);
        }

        /// <summary>
        /// الأدمن يوافق أو يرفض طلب الإرجاع
        /// </summary>
        [HttpPost("admin/respond")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminRespond([FromBody] AdminReturnResponseDto dto)
        {
            var adminId = GetUserId();
            var result = await _returnService.AdminRespondToReturn(adminId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// تعيين مندوب لاستلام المرتجع
        /// </summary>
        [HttpPost("admin/assign-agent")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> AssignAgent([FromBody] AssignReturnAgentDto dto)
        {
            var result = await _returnService.AssignReturnAgent(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// تسجيل وصول المرتجع للمخزن
        /// </summary>
        [HttpPatch("admin/{id}/received")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> MarkReceived(int id)
        {
            var employeeId = GetUserId();
            var result = await _returnService.MarkReturnReceivedInWarehouse(id, employeeId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// تسجيل نتيجة فحص المرتجع
        /// </summary>
        [HttpPost("admin/inspection")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> RecordInspection([FromBody] ReturnInspectionDto dto)
        {
            var inspectorId = GetUserId();
            var result = await _returnService.RecordInspectionResult(inspectorId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// معالجة الاسترداد
        /// </summary>
        [HttpPost("admin/refund")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ProcessRefund([FromBody] ProcessRefundDto dto)
        {
            var adminId = GetUserId();
            var result = await _returnService.ProcessRefund(adminId, dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// إحصائيات المرتجعات العامة
        /// </summary>
        [HttpGet("admin/statistics")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStatistics([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            var result = await _returnService.GetReturnStatistics(fromDate, toDate);
            return Ok(result);
        }

        #endregion

        #region Delivery Agent Endpoints

        /// <summary>
        /// المندوب يشوف مهام استلام المرتجعات
        /// </summary>
        [HttpGet("agent/tasks")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> GetAgentTasks()
        {
            var agentId = GetUserId();
            var result = await _returnService.GetAgentReturnTasks(agentId);
            return Ok(result);
        }

        /// <summary>
        /// المندوب يأكد استلام المرتجع من العميل
        /// </summary>
        [HttpPatch("agent/{id}/pickup")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> ConfirmPickup(int id)
        {
            var agentId = GetUserId();
            var result = await _returnService.ConfirmReturnPickup(id, agentId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>
        /// المندوب يسلم المرتجع للمخزن
        /// </summary>
        [HttpPatch("agent/{id}/deliver-warehouse")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> DeliverToWarehouse(int id)
        {
            var agentId = GetUserId();
            var result = await _returnService.DeliverReturnToWarehouse(id, agentId);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        #endregion
    }
}