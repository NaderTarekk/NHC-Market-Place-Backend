// 4. HomeService.cs
using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Repositories;

namespace MarketPlace.Application.Services
{
    public class HomeService : IHomeService
    {
        private readonly IHomeRepository _homeRepository;

        public HomeService(IHomeRepository homeRepository)
        {
            _homeRepository = homeRepository;
        }

        public async Task<ApiResponse<IEnumerable<BannerDto>>> GetActiveBanners()
        {
            try
            {
                var banners = await _homeRepository.GetActiveBannersAsync();
                var bannerDtos = banners.Select(b => new BannerDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    TitleAr = b.TitleAr,
                    Subtitle = b.Subtitle,
                    SubtitleAr = b.SubtitleAr,
                    ImageUrl = b.ImageUrl,
                    ButtonText = b.ButtonText,
                    ButtonTextAr = b.ButtonTextAr,
                    ButtonLink = b.ButtonLink,
                    IsActive = b.IsActive,
                    //Order = b.Order
                });

                return ApiResponse<IEnumerable<BannerDto>>.SuccessResponse(
                    bannerDtos,
                    "Banners retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<BannerDto>>.ErrorResponse(
                    $"Error retrieving banners: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<IEnumerable<FeaturedSectionDto>>> GetActiveFeaturedSections()
        {
            try
            {
                var sections = await _homeRepository.GetActiveFeaturedSectionsAsync();
                var sectionDtos = sections.Select(s => new FeaturedSectionDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    TitleAr = s.TitleAr,
                    SectionType = s.SectionType,
                    DisplayType = s.DisplayType,
                    ItemsToShow = s.ItemsToShow,
                    IsActive = s.IsActive,
                    Order = s.Order
                });

                return ApiResponse<IEnumerable<FeaturedSectionDto>>.SuccessResponse(
                    sectionDtos,
                    "Featured sections retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<FeaturedSectionDto>>.ErrorResponse(
                    $"Error retrieving featured sections: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<IEnumerable<ProductDto>>> GetSectionProducts(int sectionId)
        {
            try
            {
                var products = await _homeRepository.GetSectionProductsAsync(sectionId);
                var productDtos = products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    NameAr = p.NameAr,
                    NameEn = p.NameEn,
                    Price = p.Price,
                    OriginalPrice = (decimal)p.OriginalPrice,
                    MainImage = p.MainImage,
                    Rating = p.Rating,
                    ReviewCount = p.ReviewCount,
                    IsActive = p.IsActive,
                    CategoryId = p.CategoryId,
                    BrandId = p.BrandId
                });

                return ApiResponse<IEnumerable<ProductDto>>.SuccessResponse(
                    productDtos,
                    "Section products retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<ProductDto>>.ErrorResponse(
                    $"Error retrieving section products: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<IEnumerable<TestimonialDto>>> GetActiveTestimonials()
        {
            try
            {
                var testimonials = await _homeRepository.GetActiveTestimonialsAsync();
                var testimonialDtos = testimonials.Select(t => new TestimonialDto
                {
                    Id = t.Id,
                    CustomerName = t.CustomerName,
                    CustomerImage = t.CustomerImage,
                    Rating = t.Rating,
                    Comment = t.Comment,
                    CommentAr = t.CommentAr,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt
                });

                return ApiResponse<IEnumerable<TestimonialDto>>.SuccessResponse(
                    testimonialDtos,
                    "Testimonials retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<TestimonialDto>>.ErrorResponse(
                    $"Error retrieving testimonials: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<HomeStatsDto>> GetHomeStats()
        {
            try
            {
                var stats = new HomeStatsDto
                {
                    TotalProducts = await _homeRepository.GetTotalProductsCountAsync(),
                    TotalCustomers = await _homeRepository.GetTotalCustomersCountAsync(),
                    TotalOrders = await _homeRepository.GetTotalOrdersCountAsync(),
                    SatisfactionRate = await _homeRepository.GetSatisfactionRateAsync()
                };

                return ApiResponse<HomeStatsDto>.SuccessResponse(
                    stats,
                    "Home stats retrieved successfully"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<HomeStatsDto>.ErrorResponse(
                    $"Error retrieving home stats: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> SubscribeNewsletter(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return ApiResponse<bool>.ErrorResponse("Email is required");
                }

                var isSubscribed = await _homeRepository.IsEmailSubscribedAsync(email);
                if (isSubscribed)
                {
                    return ApiResponse<bool>.ErrorResponse("Email is already subscribed");
                }

                var subscription = new NewsletterSubscription
                {
                    Email = email.ToLower().Trim()
                };

                await _homeRepository.AddNewsletterSubscriptionAsync(subscription);

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "Successfully subscribed to newsletter"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    $"Error subscribing to newsletter: {ex.Message}"
                );
            }
        }
    }
}