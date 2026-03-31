using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReview _review;

        public ReviewsController(IReview review)
        {
            _review = review;
        }

        // ✅ Get All Reviews (Admin Only)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] ReviewFilterParams filterParams)
        {
            var result = await _review.GetAll(filterParams);
            return Ok(result);
        }

        // ✅ Get Product Reviews (Public)
        [HttpGet("product/{productId:int}")]
        public async Task<IActionResult> GetProductReviews(int productId)
        {
            var result = await _review.GetProductReviews(productId);
            return Ok(result);
        }

        // ✅ Create Review
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto dto)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _review.Create(dto, userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ✅ Update Review
        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateReviewDto dto)
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _review.Update(id, dto, userId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ✅ Delete Review
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue("uid");
            var isAdmin = User.IsInRole("Admin");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _review.Delete(id, userId, isAdmin);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ✅ Approve Review (Admin)
        [HttpPatch("{id:int}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var result = await _review.Approve(id);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ✅ Reject Review (Admin) - جديد
        [HttpPatch("{id:int}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var result = await _review.Reject(id);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ✅ Get Pending Reviews (Admin)
        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPending([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _review.GetPendingReviews(page, pageSize);
            return Ok(result);
        }

        // ✅ Get My Reviews (User)
        [HttpGet("my-reviews")]
        [Authorize]
        public async Task<IActionResult> GetMyReviews()
        {
            var userId = User.FindFirstValue("uid");
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _review.GetUserReviews(userId);
            return Ok(result);
        }
    }
}