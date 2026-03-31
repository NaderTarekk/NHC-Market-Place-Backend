// 5. HomeController.cs (محدث)
using MarketPlace.Application.Interfaces;
using MarketPlace.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        [HttpGet("banners")]
        public async Task<IActionResult> GetBanners()
        {
            var result = await _homeService.GetActiveBanners();
            return Ok(result);
        }

        [HttpGet("featured-sections")]
        public async Task<IActionResult> GetFeaturedSections()
        {
            var result = await _homeService.GetActiveFeaturedSections();
            return Ok(result);
        }

        [HttpGet("sections/{sectionId}/products")]
        public async Task<IActionResult> GetSectionProducts(int sectionId)
        {
            var result = await _homeService.GetSectionProducts(sectionId);
            return Ok(result);
        }

        [HttpGet("testimonials")]
        public async Task<IActionResult> GetTestimonials()
        {
            var result = await _homeService.GetActiveTestimonials();
            return Ok(result);
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var result = await _homeService.GetHomeStats();
            return Ok(result);
        }

        [HttpPost("newsletter/subscribe")]
        public async Task<IActionResult> SubscribeNewsletter([FromBody] NewsletterSubscribeRequest request)
        {
            var result = await _homeService.SubscribeNewsletter(request.Email);
            return Ok(result);
        }
    }

    public class NewsletterSubscribeRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}