using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly MarketPlaceDbContext _context;

        public HomeRepository(MarketPlaceDbContext context)
        {
            _context = context;
        }

        #region Banners

        public async Task<IEnumerable<Banner>> GetActiveBannersAsync()
        {
            return await _context.TbBanners
                .Where(b => b.IsActive)
                //.OrderBy(b => b.Order)
                .ToListAsync();
        }

        public async Task<Banner?> GetBannerByIdAsync(int id)
        {
            return await _context.TbBanners.FindAsync(id);
        }

        public async Task<Banner> AddBannerAsync(Banner banner)
        {
            banner.CreatedAt = DateTime.UtcNow;
            await _context.TbBanners.AddAsync(banner);
            await _context.SaveChangesAsync();
            return banner;
        }

        public async Task<Banner> UpdateBannerAsync(Banner banner)
        {
            _context.TbBanners.Update(banner);
            await _context.SaveChangesAsync();
            return banner;
        }

        public async Task<bool> DeleteBannerAsync(int id)
        {
            var banner = await _context.TbBanners.FindAsync(id);
            if (banner == null) return false;

            _context.TbBanners.Remove(banner);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Featured Sections

        public async Task<IEnumerable<FeaturedSection>> GetActiveFeaturedSectionsAsync()
        {
            return await _context.TbFeaturedSections
                .Where(s => s.IsActive)
                .OrderBy(s => s.Order)
                .ToListAsync();
        }

        public async Task<FeaturedSection?> GetFeaturedSectionByIdAsync(int id)
        {
            return await _context.TbFeaturedSections.FindAsync(id);
        }

        public async Task<FeaturedSection> AddFeaturedSectionAsync(FeaturedSection section)
        {
            section.CreatedAt = DateTime.UtcNow;
            await _context.TbFeaturedSections.AddAsync(section);
            await _context.SaveChangesAsync();
            return section;
        }

        public async Task<FeaturedSection> UpdateFeaturedSectionAsync(FeaturedSection section)
        {
            _context.TbFeaturedSections.Update(section);
            await _context.SaveChangesAsync();
            return section;
        }

        public async Task<bool> DeleteFeaturedSectionAsync(int id)
        {
            var section = await _context.TbFeaturedSections.FindAsync(id);
            if (section == null) return false;

            _context.TbFeaturedSections.Remove(section);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Section Products

        public async Task<IEnumerable<Product>> GetSectionProductsAsync(int sectionId)
        {
            var sectionProducts = await _context.TbSectionProducts
                .Where(sp => sp.FeaturedSectionId == sectionId)
                .Include(sp => sp.Product)
                    .ThenInclude(p => p.Images)
                .Include(sp => sp.Product)
                    .ThenInclude(p => p.Reviews)
                .Include(sp => sp.Product)
                    .ThenInclude(p => p.Category)
                .Include(sp => sp.Product)
                    .ThenInclude(p => p.Brand)
                .OrderBy(sp => sp.Order)
                .ToListAsync();

            return sectionProducts.Select(sp => sp.Product).ToList();
        }

        public async Task<bool> AddProductToSectionAsync(int sectionId, int productId)
        {
            var section = await _context.TbFeaturedSections.FindAsync(sectionId);
            var product = await _context.TbProducts.FindAsync(productId);

            if (section == null || product == null) return false;

            var exists = await _context.TbSectionProducts
                .AnyAsync(sp => sp.FeaturedSectionId == sectionId && sp.ProductId == productId);

            if (exists) return false;

            var maxOrder = await _context.TbSectionProducts
                .Where(sp => sp.FeaturedSectionId == sectionId)
                .MaxAsync(sp => (int?)sp.Order) ?? 0;

            var sectionProduct = new SectionProduct
            {
                FeaturedSectionId = sectionId,
                ProductId = productId,
                Order = maxOrder + 1
            };

            await _context.TbSectionProducts.AddAsync(sectionProduct);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveProductFromSectionAsync(int sectionId, int productId)
        {
            var sectionProduct = await _context.TbSectionProducts
                .FirstOrDefaultAsync(sp => sp.FeaturedSectionId == sectionId && sp.ProductId == productId);

            if (sectionProduct == null) return false;

            _context.TbSectionProducts.Remove(sectionProduct);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Testimonials

        public async Task<IEnumerable<Testimonial>> GetActiveTestimonialsAsync()
        {
            return await _context.TbTestimonials
                .Where(t => t.IsActive)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<Testimonial?> GetTestimonialByIdAsync(int id)
        {
            return await _context.TbTestimonials.FindAsync(id);
        }

        public async Task<Testimonial> AddTestimonialAsync(Testimonial testimonial)
        {
            testimonial.CreatedAt = DateTime.UtcNow;
            await _context.TbTestimonials.AddAsync(testimonial);
            await _context.SaveChangesAsync();
            return testimonial;
        }

        public async Task<Testimonial> UpdateTestimonialAsync(Testimonial testimonial)
        {
            _context.TbTestimonials.Update(testimonial);
            await _context.SaveChangesAsync();
            return testimonial;
        }

        public async Task<bool> DeleteTestimonialAsync(int id)
        {
            var testimonial = await _context.TbTestimonials.FindAsync(id);
            if (testimonial == null) return false;

            _context.TbTestimonials.Remove(testimonial);
            await _context.SaveChangesAsync();
            return true;
        }

        #endregion

        #region Stats

        public async Task<int> GetTotalProductsCountAsync()
        {
            return await _context.TbProducts
                .Where(p => p.IsActive)
                .CountAsync();
        }

        public async Task<int> GetTotalCustomersCountAsync()
        {
            return await _context.Users
                .Where(u => u.Role == "Customer")
                .CountAsync();
        }

        public async Task<int> GetTotalOrdersCountAsync()
        {
            // استخدم فقط Delivered إذا كان هو الموجود في OrderStatus
            return await _context.TbOrders
                .Where(o => o.Status == OrderStatus.Delivered)
                .CountAsync();
        }

        public async Task<decimal> GetSatisfactionRateAsync()
        {
            var reviews = await _context.TbReviews.ToListAsync();

            if (!reviews.Any()) return 0;

            var averageRating = reviews.Average(r => (decimal)r.Rating);
            return Math.Round((averageRating / 5) * 100, 0);
        }

        #endregion

        #region Newsletter

        public async Task<NewsletterSubscription> AddNewsletterSubscriptionAsync(NewsletterSubscription subscription)
        {
            subscription.SubscribedAt = DateTime.UtcNow;
            subscription.IsActive = true;

            await _context.TbNewsletterSubscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();
            return subscription;
        }

        public async Task<bool> IsEmailSubscribedAsync(string email)
        {
            return await _context.TbNewsletterSubscriptions
                .AnyAsync(n => n.Email.ToLower() == email.ToLower() && n.IsActive);
        }

        #endregion
    }
}