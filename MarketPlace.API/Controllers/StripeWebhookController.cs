using MarketPlace.Application.Interfaces;
using MarketPlace.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System.IO;
using System.Threading.Tasks;

namespace MarketPlace.API.Controllers
{
    [Route("api/webhook")]
    [ApiController]
    public class StripeWebhookController : ControllerBase
    {
        private readonly IStripeService _stripeService;

        public StripeWebhookController(IStripeService stripeService)
        {
            _stripeService = stripeService;
        }

        [HttpPost("stripe")]
        public async Task<IActionResult> HandleStripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var signature = Request.Headers["Stripe-Signature"];

            try
            {
                // Verify webhook signature
                var isValid = await _stripeService.VerifyWebhookSignature(json, signature);

                if (!isValid)
                    return BadRequest("Invalid signature");

                // Parse the event
                var stripeEvent = EventUtility.ParseEvent(json);

                // Handle the event
                await _stripeService.HandleWebhookEvent(stripeEvent);

                return Ok();
            }
            catch (StripeException e)
            {
                return BadRequest(new { error = e.Message });
            }
            catch (Exception e)
            {
                return StatusCode(500, new { error = e.Message });
            }
        }
    }
}