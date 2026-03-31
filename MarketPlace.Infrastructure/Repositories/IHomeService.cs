using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;

namespace MarketPlace.Infrastructure.Repositories
{
    public interface IHomeService
    {
        Task<ApiResponse<IEnumerable<BannerDto>>> GetActiveBanners();
        Task<ApiResponse<IEnumerable<FeaturedSectionDto>>> GetActiveFeaturedSections();
        Task<ApiResponse<IEnumerable<ProductDto>>> GetSectionProducts(int sectionId);
        Task<ApiResponse<IEnumerable<TestimonialDto>>> GetActiveTestimonials();
        Task<ApiResponse<HomeStatsDto>> GetHomeStats();
        Task<ApiResponse<bool>> SubscribeNewsletter(string email);
    }
}
