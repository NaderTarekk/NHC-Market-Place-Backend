using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    namespace MarketPlace.Infrastructure.Repositories
    {
        public class ReviewRepo : IReview
        {
            private readonly MarketPlaceDbContext _context;

            public ReviewRepo(MarketPlaceDbContext context)
            {
                _context = context;
            }

            public async Task<PagedResponse<List<ReviewResponseDto>>> GetAll(ReviewFilterParams filterParams)
            {
                var query = _context.TbReviews
                    .Include(r => r.User)
                    .Include(r => r.Product)
                    .AsQueryable();

                // Filtering
                if (filterParams.ProductId.HasValue)
                    query = query.Where(r => r.ProductId == filterParams.ProductId.Value);

                if (filterParams.IsApproved.HasValue)
                    query = query.Where(r => r.IsApproved == filterParams.IsApproved.Value);

                if (filterParams.Rating.HasValue)
                    query = query.Where(r => r.Rating == filterParams.Rating.Value);

                if (!string.IsNullOrWhiteSpace(filterParams.SearchTerm))
                {
                    var search = filterParams.SearchTerm.ToLower();
                    query = query.Where(r =>
                        r.Comment.ToLower().Contains(search) ||
                        r.User.FullName.ToLower().Contains(search) ||
                        r.Product.NameAr.ToLower().Contains(search) ||
                        r.Product.NameEn.ToLower().Contains(search));
                }

                var totalCount = await query.CountAsync();

                var reviews = await query
                    .OrderByDescending(r => r.CreatedAt)
                    .Skip((filterParams.PageNumber - 1) * filterParams.PageSize)
                    .Take(filterParams.PageSize)
                    .Select(r => new ReviewResponseDto
                    {
                        Id = r.Id,
                        ProductId = r.ProductId,
                        ProductNameAr = r.Product.NameAr,
                        ProductNameEn = r.Product.NameEn,
                        UserId = r.UserId,
                        UserName = r.User.FullName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        IsApproved = r.IsApproved,
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync();

                return PagedResponse<List<ReviewResponseDto>>.SuccessResponse(
                    reviews,
                    filterParams.PageNumber,
                    filterParams.PageSize,
                    totalCount,
                    "تم جلب التقييمات بنجاح"
                );
            }

            public async Task<ApiResponse<ReviewResponseDto>> Reject(int id)
            {
                var review = await _context.TbReviews
                    .Include(r => r.User)
                    .Include(r => r.Product)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (review == null)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("التقييم غير موجود");

                _context.TbReviews.Remove(review);
                await _context.SaveChangesAsync();

                return ApiResponse<ReviewResponseDto>.SuccessResponse(null, "تم رفض وحذف التقييم بنجاح");
            }

            public async Task<ApiResponse<List<ReviewResponseDto>>> GetProductReviews(int productId)
            {
                var reviews = await _context.TbReviews
                    .Include(r => r.User)
                    .Where(r => r.ProductId == productId && r.IsApproved)
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new ReviewResponseDto
                    {
                        Id = r.Id,
                        ProductId = r.ProductId,
                        UserId = r.UserId,
                        UserName = r.User.FullName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        IsApproved = r.IsApproved,
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync();

                return ApiResponse<List<ReviewResponseDto>>.SuccessResponse(reviews);
            }

            public async Task<ApiResponse<ReviewResponseDto>> Create(CreateReviewDto dto, string userId)
            {
                // Validate rating
                if (dto.Rating < 1 || dto.Rating > 5)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("التقييم يجب أن يكون بين 1 و 5");

                // Check product exists
                var product = await _context.TbProducts.FindAsync(dto.ProductId);
                if (product == null)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("المنتج غير موجود");

                // Check if user already reviewed
                var exists = await _context.TbReviews
                    .AnyAsync(r => r.ProductId == dto.ProductId && r.UserId == userId);

                if (exists)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("لقد قمت بتقييم هذا المنتج مسبقاً");

                var review = new Review
                {
                    ProductId = dto.ProductId,
                    UserId = userId,
                    Rating = dto.Rating,
                    Comment = dto.Comment,
                    IsApproved = false,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.TbReviews.AddAsync(review);
                await _context.SaveChangesAsync();

                await _context.Entry(review).Reference(r => r.User).LoadAsync();

                return ApiResponse<ReviewResponseDto>.SuccessResponse(new ReviewResponseDto
                {
                    Id = review.Id,
                    ProductId = review.ProductId,
                    UserId = review.UserId,
                    UserName = review.User?.FullName,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    IsApproved = review.IsApproved,
                    CreatedAt = review.CreatedAt
                }, "تم إضافة التقييم بنجاح، في انتظار الموافقة");
            }

            public async Task<ApiResponse<ReviewResponseDto>> Update(int id, UpdateReviewDto dto, string userId)
            {
                var review = await _context.TbReviews
                    .Include(r => r.User)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (review == null)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("التقييم غير موجود");

                if (review.UserId != userId)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("غير مصرح لك بتعديل هذا التقييم");

                if (dto.Rating.HasValue)
                {
                    if (dto.Rating < 1 || dto.Rating > 5)
                        return ApiResponse<ReviewResponseDto>.FailureResponse("التقييم يجب أن يكون بين 1 و 5");
                    review.Rating = dto.Rating.Value;
                }

                if (dto.Comment != null)
                    review.Comment = dto.Comment;

                review.IsApproved = false;  // Reset approval

                await _context.SaveChangesAsync();

                return ApiResponse<ReviewResponseDto>.SuccessResponse(new ReviewResponseDto
                {
                    Id = review.Id,
                    ProductId = review.ProductId,
                    UserId = review.UserId,
                    UserName = review.User?.FullName,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    IsApproved = review.IsApproved,
                    CreatedAt = review.CreatedAt
                }, "تم تحديث التقييم بنجاح");
            }

            public async Task<ApiResponse> Delete(int id, string userId, bool isAdmin)
            {
                var review = await _context.TbReviews.FindAsync(id);

                if (review == null)
                    return ApiResponse.FailureResponse("التقييم غير موجود");

                if (!isAdmin && review.UserId != userId)
                    return ApiResponse.FailureResponse("غير مصرح لك بحذف هذا التقييم");

                _context.TbReviews.Remove(review);
                await _context.SaveChangesAsync();

                // Update product rating
                await UpdateProductRating(review.ProductId);

                return ApiResponse.SuccessResponse("تم حذف التقييم بنجاح");
            }

            public async Task<ApiResponse<ReviewResponseDto>> Approve(int id)
            {
                var review = await _context.TbReviews
                    .Include(r => r.User)
                    .Include(r => r.Product)
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (review == null)
                    return ApiResponse<ReviewResponseDto>.FailureResponse("التقييم غير موجود");

                review.IsApproved = true;
                await _context.SaveChangesAsync();

                // Update product rating
                await UpdateProductRating(review.ProductId);

                return ApiResponse<ReviewResponseDto>.SuccessResponse(new ReviewResponseDto
                {
                    Id = review.Id,
                    ProductId = review.ProductId,
                    ProductNameAr = review.Product?.NameAr,
                    ProductNameEn = review.Product?.NameEn,
                    UserId = review.UserId,
                    UserName = review.User?.FullName,
                    Rating = review.Rating,
                    Comment = review.Comment,
                    IsApproved = review.IsApproved,
                    CreatedAt = review.CreatedAt
                }, "تم اعتماد التقييم بنجاح");
            }

            public async Task<PagedResponse<List<ReviewResponseDto>>> GetPendingReviews(int page = 1, int pageSize = 10)
            {
                var query = _context.TbReviews
                    .Include(r => r.User)
                    .Include(r => r.Product)
                    .Where(r => !r.IsApproved)
                    .OrderBy(r => r.CreatedAt);

                var totalCount = await query.CountAsync();

                var reviews = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(r => new ReviewResponseDto
                    {
                        Id = r.Id,
                        ProductId = r.ProductId,
                        ProductNameAr = r.Product.NameAr,
                        ProductNameEn = r.Product.NameEn,
                        UserId = r.UserId,
                        UserName = r.User.FullName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        IsApproved = r.IsApproved,
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync();

                return PagedResponse<List<ReviewResponseDto>>.SuccessResponse(reviews, page, pageSize, totalCount);
            }

            private async Task UpdateProductRating(int productId)
            {
                var product = await _context.TbProducts.FindAsync(productId);
                if (product == null) return;

                var approvedReviews = await _context.TbReviews
                    .Where(r => r.ProductId == productId && r.IsApproved)
                    .ToListAsync();

                if (approvedReviews.Any())
                {
                    product.Rating = (decimal)approvedReviews.Average(r => r.Rating);
                    product.ReviewCount = approvedReviews.Count;
                }
                else
                {
                    product.Rating = 0;
                    product.ReviewCount = 0;
                }

                await _context.SaveChangesAsync();
            }

            public async Task<ApiResponse<List<ReviewResponseDto>>> GetUserReviews(string userId)
            {
                var reviews = await _context.TbReviews
                    .Include(r => r.User)
                    .Include(r => r.Product)
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new ReviewResponseDto
                    {
                        Id = r.Id,
                        ProductId = r.ProductId,
                        ProductNameAr = r.Product.NameAr,
                        ProductNameEn = r.Product.NameEn,
                        ProductImage = r.Product.MainImage,
                        UserId = r.UserId,
                        UserName = r.User.FullName,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        IsApproved = r.IsApproved,
                        CreatedAt = r.CreatedAt
                    })
                    .ToListAsync();

                return ApiResponse<List<ReviewResponseDto>>.SuccessResponse(reviews);
            }
        }
    }
}
