using MarketPlace.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlist _wishlist;

        public WishlistController(IWishlist wishlist)
        {
            _wishlist = wishlist;
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _wishlist.GetUserWishlist(userId);
            return Ok(result);
        }

        [HttpPost("{productId:int}")]
        public async Task<IActionResult> AddItem(int productId)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _wishlist.AddItem(userId, productId);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> RemoveItem(int productId)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _wishlist.RemoveItem(userId, productId);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("{productId:int}/toggle")]
        public async Task<IActionResult> Toggle(int productId)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _wishlist.Toggle(userId, productId);
            return Ok(result);
        }

        [HttpGet("{productId:int}/check")]
        public async Task<IActionResult> IsInWishlist(int productId)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _wishlist.IsInWishlist(userId, productId);
            return Ok(result);
        }
    }
}