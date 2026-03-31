// 1. IHomeRepository.cs
using MarketPlace.Domain.Entities;

namespace MarketPlace.Application.Interfaces
{
    public interface IHomeRepository
    {
        // Banners
        Task<IEnumerable<Banner>> GetActiveBannersAsync();
        Task<Banner?> GetBannerByIdAsync(int id);
        Task<Banner> AddBannerAsync(Banner banner);
        Task<Banner> UpdateBannerAsync(Banner banner);
        Task<bool> DeleteBannerAsync(int id);

        // Featured Sections
        Task<IEnumerable<FeaturedSection>> GetActiveFeaturedSectionsAsync();
        Task<FeaturedSection?> GetFeaturedSectionByIdAsync(int id);
        Task<FeaturedSection> AddFeaturedSectionAsync(FeaturedSection section);
        Task<FeaturedSection> UpdateFeaturedSectionAsync(FeaturedSection section);
        Task<bool> DeleteFeaturedSectionAsync(int id);

        // Section Products
        Task<IEnumerable<Product>> GetSectionProductsAsync(int sectionId);
        Task<bool> AddProductToSectionAsync(int sectionId, int productId);
        Task<bool> RemoveProductFromSectionAsync(int sectionId, int productId);

        // Testimonials
        Task<IEnumerable<Testimonial>> GetActiveTestimonialsAsync();
        Task<Testimonial?> GetTestimonialByIdAsync(int id);
        Task<Testimonial> AddTestimonialAsync(Testimonial testimonial);
        Task<Testimonial> UpdateTestimonialAsync(Testimonial testimonial);
        Task<bool> DeleteTestimonialAsync(int id);

        // Stats
        Task<int> GetTotalProductsCountAsync();
        Task<int> GetTotalCustomersCountAsync();
        Task<int> GetTotalOrdersCountAsync();
        Task<decimal> GetSatisfactionRateAsync();

        // Newsletter
        Task<NewsletterSubscription> AddNewsletterSubscriptionAsync(NewsletterSubscription subscription);
        Task<bool> IsEmailSubscribedAsync(string email);
    }
}