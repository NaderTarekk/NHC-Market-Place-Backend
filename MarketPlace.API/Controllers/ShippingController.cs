using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.DTOs.MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ShippingController : ControllerBase
    {
        private readonly IShipping _shipping;

        public ShippingController(IShipping shipping)
        {
            _shipping = shipping;
        }

        private string GetUserId() => User.FindFirstValue("uid") ?? "";

        #region Shipments

        [HttpGet("shipments")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> GetAllShipments([FromQuery] ShipmentFilterDto filter)
        {
            var result = await _shipping.GetAllShipments(filter);
            return Ok(result);
        }

        [HttpGet("shipments/{id:int}")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> GetShipmentById(int id)
        {
            var result = await _shipping.GetShipmentById(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpGet("shipments/barcode/{barcode}")]
        [Authorize(Roles = "Admin,ShippingEmployee,DeliveryAgent")]
        public async Task<IActionResult> GetShipmentByBarcode(string barcode)
        {
            var result = await _shipping.GetShipmentByBarcode(barcode);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpPatch("shipments/{id:int}/status")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> UpdateShipmentStatus(int id, [FromBody] ShipmentStatus status)
        {
            var result = await _shipping.UpdateShipmentStatus(id, status);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("shipments/{id:int}/ready-for-pickup")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> MarkReadyForPickup(int id)
        {
            var result = await _shipping.MarkReadyForPickup(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("shipments/{id:int}/delivered")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> MarkShipmentDelivered(int id)
        {
            var result = await _shipping.MarkShipmentDelivered(id);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        #endregion

        #region VendorOrders

        [HttpGet("vendor-orders")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> GetAllVendorOrders([FromQuery] VendorOrderFilterDto filter)
        {
            var result = await _shipping.GetAllVendorOrders(filter);
            return Ok(result);
        }

        [HttpGet("vendor-orders/pending")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> GetPendingVendorOrders()
        {
            var result = await _shipping.GetPendingVendorOrders();
            return Ok(result);
        }

        [HttpGet("vendor-orders/{id:int}")]
        [Authorize(Roles = "Admin,ShippingEmployee,DeliveryAgent,Vendor")]
        public async Task<IActionResult> GetVendorOrderById(int id)
        {
            var result = await _shipping.GetVendorOrderById(id);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpGet("vendor-orders/barcode/{barcode}")]
        [Authorize(Roles = "Admin,ShippingEmployee,DeliveryAgent")]
        public async Task<IActionResult> GetVendorOrderByBarcode(string barcode)
        {
            var result = await _shipping.GetVendorOrderByBarcode(barcode);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        #endregion

        #region Shipping Employee - Assignment

        [HttpPost("assign-agent")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> AssignDeliveryAgent([FromBody] AssignDeliveryAgentDto dto)
        {
            var result = await _shipping.AssignDeliveryAgent(dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("bulk-assign")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> BulkAssignDeliveryAgent([FromBody] BulkAssignDto dto)
        {
            var result = await _shipping.BulkAssignDeliveryAgent(dto);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("delivery-agents")]
        [Authorize(Roles = "Admin,ShippingEmployee")]
        public async Task<IActionResult> GetAvailableDeliveryAgents()
        {
            var result = await _shipping.GetAvailableDeliveryAgents();
            return Ok(result);
        }

        #endregion

        #region Delivery Agent

        [HttpGet("agent/tasks")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> GetMyTasks()
        {
            var agentId = GetUserId();
            var result = await _shipping.GetAgentTasks(agentId);
            return Ok(result);
        }

        [HttpPost("agent/heading-to-vendor/{vendorOrderId:int}")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> AgentHeadingToVendor(int vendorOrderId)
        {
            var agentId = GetUserId();
            var result = await _shipping.AgentHeadingToVendor(vendorOrderId, agentId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("agent/pick/{vendorOrderId:int}")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> PickFromVendor(int vendorOrderId)
        {
            var agentId = GetUserId();
            var result = await _shipping.PickFromVendor(vendorOrderId, agentId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("agent/deliver-warehouse/{vendorOrderId:int}")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> DeliverToWarehouse(int vendorOrderId)
        {
            var agentId = GetUserId();
            var result = await _shipping.DeliverToWarehouse(vendorOrderId, agentId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("agent/deliver-customer/{vendorOrderId:int}")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> DeliverToCustomer(int vendorOrderId)
        {
            var agentId = GetUserId();
            var result = await _shipping.DeliverToCustomer(vendorOrderId, agentId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        #endregion

        #region Vendor

        [HttpGet("vendor/orders")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetVendorPendingOrders()
        {
            var vendorId = GetUserId();
            var result = await _shipping.GetVendorPendingOrders(vendorId);
            return Ok(result);
        }

        [HttpGet("vendor/all-orders")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetVendorAllOrders()
        {
            var vendorId = GetUserId();
            var result = await _shipping.GetVendorAllOrders(vendorId);
            return Ok(result);
        }

        [HttpPost("vendor/confirm-handover/{vendorOrderId:int}")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> ConfirmHandoverToAgent(int vendorOrderId)
        {
            var vendorId = GetUserId();
            var result = await _shipping.ConfirmHandoverToAgent(vendorOrderId, vendorId);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        #endregion

        #region Barcode Scanner

        [HttpGet("scan/{barcode}")]
        [Authorize(Roles = "Admin,ShippingEmployee,DeliveryAgent")]
        public async Task<IActionResult> ScanBarcode(string barcode)
        {
            var result = await _shipping.ScanBarcode(barcode);
            if (!result.Success) return NotFound(result);
            return Ok(result);
        }

        [HttpGet("admin/agent/{agentId}/summary")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAgentSummaryForAdmin(string agentId)
        {
            var result = await _shipping.GetAgentOrdersSummary(agentId);
            return Ok(result);
        }

        // للـ Agent: يشوف بياناته هو بس
        [HttpGet("agent/my-summary")]
        [Authorize(Roles = "DeliveryAgent")]
        public async Task<IActionResult> GetMyOrdersSummary()
        {
            var agentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var result = await _shipping.GetAgentOrdersSummary(agentId);
            return Ok(result);
        }

        #endregion
    }
}