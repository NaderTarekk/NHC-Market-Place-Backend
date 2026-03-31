using MarketPlace.Application.Interfaces;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace MarketPlace.Infrastructure.Repositories
{
    public class StripeService : IStripeService
    {
        private readonly string _secretKey;
        private readonly string _webhookSecret;
        private readonly string _successUrl;
        private readonly string _cancelUrl;
        private readonly MarketPlaceDbContext _context;

        public StripeService(IConfiguration configuration, MarketPlaceDbContext context)
        {
            _secretKey = configuration["Stripe:SecretKey"];
            _webhookSecret = configuration["Stripe:WebhookSecret"];
            _successUrl = configuration["Stripe:SuccessUrl"];
            _cancelUrl = configuration["Stripe:CancelUrl"];
            _context = context;

            StripeConfiguration.ApiKey = _secretKey;
        }

        public async Task<string> CreateCheckoutSession(int orderId, decimal amount, string customerEmail, string customerName)
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "sar", // Saudi Riyal
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Order #{orderId}",
                                Description = "MarketPlace Order Payment"
                            },
                            UnitAmount = (long)(amount * 100) // Convert to halalas (cents)
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = _successUrl,
                CancelUrl = _cancelUrl,
                CustomerEmail = customerEmail,
                ClientReferenceId = orderId.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    { "order_id", orderId.ToString() },
                    { "customer_name", customerName }
                }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return session.Url; // Return checkout URL
        }

        public async Task<bool> VerifyWebhookSignature(string json, string signature)
        {
            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    signature,
                    _webhookSecret
                );
                return true;
            }
            catch (StripeException)
            {
                return false;
            }
        }

        public async Task HandleWebhookEvent(Event stripeEvent)
        {
            switch (stripeEvent.Type)
            {
                case "checkout.session.completed":
                    await HandleCheckoutSessionCompleted(stripeEvent);
                    break;

                case "payment_intent.succeeded":
                    await HandlePaymentIntentSucceeded(stripeEvent);
                    break;

                case "payment_intent.payment_failed":
                    await HandlePaymentIntentFailed(stripeEvent);
                    break;
            }
        }

        private async Task HandleCheckoutSessionCompleted(Event stripeEvent)
        {
            var session = stripeEvent.Data.Object as Session;

            if (session == null || !int.TryParse(session.ClientReferenceId, out int orderId))
                return;

            var order = await _context.TbOrders.FindAsync(orderId);

            if (order == null)
                return;

            order.PaymentStatus = Domain.Enums.PaymentStatus.Paid;
            order.Status = Domain.Enums.OrderStatus.Confirmed;
            order.StripeSessionId = session.Id;
            order.StripePaymentIntentId = session.PaymentIntentId;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        private async Task HandlePaymentIntentSucceeded(Event stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

            if (paymentIntent == null)
                return;

            var order = await _context.TbOrders
                .FirstOrDefaultAsync(o => o.StripePaymentIntentId == paymentIntent.Id);

            if (order == null)
                return;

            order.PaymentStatus = Domain.Enums.PaymentStatus.Paid;
            order.Status = Domain.Enums.OrderStatus.Confirmed;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        private async Task HandlePaymentIntentFailed(Event stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;

            if (paymentIntent == null)
                return;

            var order = await _context.TbOrders
                .FirstOrDefaultAsync(o => o.StripePaymentIntentId == paymentIntent.Id);

            if (order == null)
                return;

            order.PaymentStatus = Domain.Enums.PaymentStatus.Failed;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}