using Stripe;

namespace MarketPlace.Application.Interfaces
{
    public interface IStripeService
    {
        Task<string> CreateCheckoutSession(int orderId, decimal amount, string customerEmail, string customerName);
        Task<bool> VerifyWebhookSignature(string json, string signature);
        Task HandleWebhookEvent(Event stripeEvent);
    }
}
