using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrder _order;
        private readonly IStripeService _stripeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(IOrder order, IStripeService stripeService, UserManager<ApplicationUser> userManager)
        {
            _order = order;
            _stripeService = stripeService;
            _userManager = userManager;
        }

        #region Customer Endpoints

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            // ✅ ADD: Generate Customer QR Code
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Unauthorized();

            // ✅ Generate CustomerQRCode if not exists
            if (string.IsNullOrEmpty(user.CustomerQRCode))
            {
                user.CustomerQRCode = $"CUSTOMER-{userId}-{DateTime.UtcNow:yyyyMMdd}";
                await _userManager.UpdateAsync(user);
            }

            var result = await _order.CreateOrder(userId, dto);

            if (!result.Success)
                return BadRequest(result);

            // If payment method is Visa, create Stripe checkout session
            if (dto.PaymentMethod?.ToLower() == "visa")
            {
                var userEmail = User.FindFirstValue("Email") ?? "";

                if (string.IsNullOrEmpty(userEmail))
                {
                    userEmail = $"{result.Data.ShippingPhone.Replace(" ", "").Replace("+", "")}@customer.temp";
                }

                var userName = result.Data.ShippingName ?? result.Data.CustomerName ?? "Customer";

                try
                {
                    var checkoutUrl = await _stripeService.CreateCheckoutSession(
                        result.Data.Id,
                        result.Data.Total,
                        userEmail,
                        userName
                    );

                    return Ok(new
                    {
                        success = true,
                        message = "Order created successfully",
                        data = result.Data,
                        checkoutUrl = checkoutUrl
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Error creating payment session: " + ex.Message
                    });
                }
            }

            return Ok(result);
        }

        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _order.GetUserOrders(userId);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = User.FindFirstValue("uid");
            var isAdmin = User.IsInRole("Admin");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _order.GetOrderById(id, userId, isAdmin);
            return Ok(result);
        }

        //[HttpPost("{id:int}/cancel")]
        //public async Task<IActionResult> CancelOrder(int id)
        //{
        //    var userId = User.FindFirstValue("uid");
        //    if (string.IsNullOrEmpty(userId))
        //        return Unauthorized();

        //    var result = await _order.CancelOrder(id, userId);
        //    if (!result.Success)
        //        return BadRequest(result);
        //    return Ok(result);
        //}

        #endregion

        #region Vendor Endpoints

        [HttpGet("vendor")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetVendorOrders()
        {
            var vendorId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _order.GetVendorOrders(vendorId);
            return Ok(result);
        }

        #endregion

        #region Admin Endpoints

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders([FromQuery] OrderFilterDto filter)
        {
            var result = await _order.GetAllOrders(filter);
            return Ok(result);
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status)
        {
            var result = await _order.UpdateStatus(id, status);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPatch("{id:int}/assign-agent")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignDeliveryAgent(int id, [FromBody] string agentId)
        {
            var result = await _order.AssignDeliveryAgent(id, agentId);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        #endregion

        #region Delivery Agent Endpoints

        [HttpGet("delivery")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> GetAgentOrders()
        {
            var agentId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(agentId))
                return Unauthorized();

            var result = await _order.GetAgentOrders(agentId);
            return Ok(result);
        }

        [HttpPatch("{id:int}/delivery-status")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> UpdateDeliveryStatus(int id, [FromBody] OrderStatus status)
        {
            var agentId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(agentId))
                return Unauthorized();

            var result = await _order.UpdateDeliveryStatus(id, agentId, status);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // FILE: MarketPlace.API/Controllers/OrdersController.cs (ADD THESE ENDPOINTS)
        // ═══════════════════════════════════════════════════════════════════════════

        // أضف هذه الـ Endpoints للـ Controller الموجود:

        // ✅ Mark as Vendor Seen
        [HttpPost("{id}/vendor-seen")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> MarkAsVendorSeen(int id)
        {
            var vendorId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _order.MarkAsVendorSeen(id, vendorId);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // ✅ Report Delivery Failure
        [HttpPost("delivery-failure")]
        [Authorize(Roles = "DeliveryAgent,ShippingEmployee")]
        public async Task<IActionResult> ReportDeliveryFailure([FromBody] ReportDeliveryFailureDto dto)
        {
            var reporterId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(reporterId))
                return Unauthorized();

            var result = await _order.ReportDeliveryFailure(reporterId, dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // ✅ Set Customer Delivery Choice
        [HttpPost("delivery-failure/customer-choice")]
        [Authorize(Roles = "DeliveryAgent,ShippingEmployee,Admin")]
        public async Task<IActionResult> SetCustomerChoice([FromBody] SetCustomerChoiceDto dto)
        {
            var result = await _order.SetCustomerDeliveryChoice(dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        // ✅ Get Delivery Failures
        [HttpGet("{id}/delivery-failures")]
        [Authorize]
        public async Task<IActionResult> GetDeliveryFailures(int id)
        {
            var result = await _order.GetOrderDeliveryFailures(id);
            return Ok(result);
        }

        // ✅ Get Failure Reasons (Static List)
        [HttpGet("failure-reasons")]
        public IActionResult GetFailureReasons()
        {
            var reasons = new List<object>
    {
        new { value = 0, labelAr = "العميل غير موجود", labelEn = "Customer Not Available" },
        new { value = 1, labelAr = "العنوان غير صحيح", labelEn = "Wrong Address" },
        new { value = 2, labelAr = "العميل رفض الاستلام", labelEn = "Customer Refused" },
        new { value = 3, labelAr = "العميل طلب التأجيل", labelEn = "Customer Requested Delay" },
        new { value = 4, labelAr = "الهاتف لا يرد", labelEn = "Phone Not Answered" },
        new { value = 5, labelAr = "المنطقة يصعب الوصول إليها", labelEn = "Area Not Accessible" },
        new { value = 99, labelAr = "سبب آخر", labelEn = "Other" }
    };

            return Ok(new { success = true, data = reasons });
        }

        // ✅ Get Delivery Options (Static List)
        [HttpGet("delivery-options")]
        public IActionResult GetDeliveryOptions()
        {
            var options = new List<object>
    {
        new { value = 0, labelAr = "استلام من المنزل", labelEn = "Home Delivery" },
        new { value = 1, labelAr = "استلام من شركة الشحن", labelEn = "Pickup from Company" }
    };

            return Ok(new { success = true, data = options });
        }

        // ✅ Update Cancel Order endpoint to accept reason
        [HttpPost("{id}/cancel")]
        [Authorize]
        public async Task<IActionResult> CancelOrder(int id, [FromBody] CancelOrderDto? dto = null)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _order.CancelOrder(id, userId, dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPatch("vendor-orders/{id}/status")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> UpdateVendorOrderStatus(int id, [FromBody] UpdateVendorOrderStatusDto dto)
        {
            var vendorId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(vendorId))
                return Unauthorized();

            var result = await _order.UpdateVendorOrderStatus(id, vendorId, dto.Status);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("scan/{orderNumber}")]
        [AllowAnonymous] // ✅ Allow anyone to scan
        public async Task<IActionResult> ScanOrderBarcode(string orderNumber)
        {
            try
            {
                var response = await _order.GetOrderByNumberAsync(orderNumber);
                return Ok(ApiResponse<OrderResponseDto>.SuccessResponse(response));
            }
            catch (Exception ex)
            {
                return NotFound(ApiResponse<OrderResponseDto>.FailureResponse("الطلب غير موجود"));
            }
        }

        [HttpGet("delivery-failures/unresolved")]
        [Authorize(Roles = "ShippingEmployee,Admin,DeliveryAgent")]
        public async Task<IActionResult> GetUnresolvedFailures()
        {
            var result = await _order.GetUnresolvedDeliveryFailures();
            return Ok(result);
        }

        public class UpdateVendorOrderStatusDto
        {
            public string Status { get; set; } = "";
        }


        #endregion
    }
}