using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WarehouseController : ControllerBase
    {
        private readonly IWarehouse _warehouseRepo;

        public WarehouseController(IWarehouse warehouseRepo)
        {
            _warehouseRepo = warehouseRepo;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // ===== SHELVES =====

        [HttpGet("shelves")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> GetAllShelves()
        {
            var result = await _warehouseRepo.GetAllShelves();
            return Ok(result);
        }

        [HttpGet("shelves/{id}")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> GetShelfById(int id)
        {
            var result = await _warehouseRepo.GetShelfById(id);
            return Ok(result);
        }

        [HttpPost("shelves")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> CreateShelf([FromBody] CreateShelfDto dto)
        {
            var result = await _warehouseRepo.CreateShelf(dto);
            return Ok(result);
        }

        [HttpDelete("shelves/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteShelf(int id)
        {
            var result = await _warehouseRepo.DeleteShelf(id);
            return Ok(result);
        }

        // ===== WAREHOUSE ORDERS =====

        [HttpGet("orders")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> GetWarehouseOrders()
        {
            var result = await _warehouseRepo.GetWarehouseOrders();
            return Ok(result);
        }

        [HttpGet("orders/qr/{qrCode}")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> GetWarehouseOrderByQR(string qrCode)
        {
            var result = await _warehouseRepo.GetWarehouseOrderByQR(qrCode);
            return Ok(result);
        }

        [HttpPost("orders/store")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> StoreOrderInShelf([FromBody] StoreOrderInShelfDto dto)
        {
            var userId = GetUserId();
            var result = await _warehouseRepo.StoreOrderInShelf(dto, userId);
            return Ok(result);
        }

        [HttpPost("orders/pickup")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> MarkAsPickedUp([FromBody] PickupOrderDto dto)
        {
            var userId = GetUserId();
            var result = await _warehouseRepo.MarkAsPickedUp(dto, userId);
            return Ok(result);
        }

        // ===== CUSTOMER ORDERS =====

        [HttpGet("customer/{customerQRCode}")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> GetCustomerOrdersByQR(string customerQRCode)
        {
            var result = await _warehouseRepo.GetCustomerOrdersByQR(customerQRCode);
            return Ok(result);
        }

        // ===== SEARCH =====

        [HttpPost("search")]
        [Authorize(Roles = "ShippingEmployee,Admin")]
        public async Task<IActionResult> SearchWarehouse([FromBody] SearchWarehouseDto dto)
        {
            var result = await _warehouseRepo.SearchWarehouse(dto);
            return Ok(result);
        }
    }
}