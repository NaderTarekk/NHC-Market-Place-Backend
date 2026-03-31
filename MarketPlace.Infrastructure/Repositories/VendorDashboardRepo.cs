using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class VendorDashboardRepo : IVendorDashboard
    {
        private readonly MarketPlaceDbContext _context;

        public VendorDashboardRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<VendorDashboardDto>> GetDashboard(string vendorId)
        {
            var now = DateTime.UtcNow;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var startOfLastMonth = startOfMonth.AddMonths(-1);

            // ═══ 1. Get Vendor Products ═══
            var products = await _context.TbProducts
                .Where(p => p.VendorId == vendorId)
                .ToListAsync();

            var totalProducts = products.Count;
            var activeProducts = products.Count(p => p.IsActive && p.Status == ProductStatus.Approved);
            var pendingProducts = products.Count(p => p.Status == ProductStatus.Pending);
            var rejectedProducts = products.Count(p => p.Status == ProductStatus.Rejected);
            var outOfStockProducts = products.Count(p => p.Stock <= 0);

            var productIds = products.Select(p => p.Id).ToList();

            // ═══ 2. Get Vendor's Order Items ═══
            var orderItems = await _context.TbOrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .Where(oi => productIds.Contains(oi.ProductId))
                .ToListAsync();

            var vendorOrders = orderItems
                .Select(oi => oi.Order)
                .DistinctBy(o => o.Id)
                .ToList();

            // ═══ 3. Orders Stats ═══
            var totalOrders = vendorOrders.Count;
            var pendingOrders = vendorOrders.Count(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Processing);
            var completedOrders = vendorOrders.Count(o => o.Status == OrderStatus.Delivered);
            var cancelledOrders = vendorOrders.Count(o => o.Status == OrderStatus.Cancelled);

            // ═══ 4. Revenue Calculation ═══
            var totalRevenue = orderItems
                .Where(oi => oi.Order.Status != OrderStatus.Cancelled)
                .Sum(oi => oi.Total);

            var thisMonthRevenue = orderItems
                .Where(oi => oi.Order.Status != OrderStatus.Cancelled && oi.Order.CreatedAt >= startOfMonth)
                .Sum(oi => oi.Total);

            var lastMonthRevenue = orderItems
                .Where(oi => oi.Order.Status != OrderStatus.Cancelled &&
                             oi.Order.CreatedAt >= startOfLastMonth &&
                             oi.Order.CreatedAt < startOfMonth)
                .Sum(oi => oi.Total);

            // ═══ 5. Reviews ═══
            var reviews = await _context.TbReviews
                .Where(r => productIds.Contains(r.ProductId))
                .ToListAsync();

            var totalReviews = reviews.Count;
            var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

            // ═══ 6. Views ═══
            var totalViews = products.Sum(p => p.ViewCount);

            // ═══ 7. Recent Orders with Shipping Distribution ═══
            var recentOrderIds = orderItems
                .OrderByDescending(oi => oi.Order.CreatedAt)
                .Select(oi => oi.OrderId)
                .Distinct()
                .Take(20)
                .ToList();

            // Get Shipments and VendorOrders mapping
            var shipmentIds = await _context.TbShipments
                .Where(s => recentOrderIds.Contains(s.OrderId))
                .Select(s => new { s.Id, s.OrderId })
                .ToListAsync();

            var shipmentIdList = shipmentIds.Select(s => s.Id).ToList();

            var vendorOrdersMap = await _context.TbVendorOrders
                .Where(vo => shipmentIdList.Contains(vo.ShipmentId) && vo.VendorId == vendorId)
                .Select(vo => new { vo.Id, vo.ShipmentId, vo.Status, vo.IsVendorSeen })
                .ToListAsync();

            var orderIdToVendorOrder = shipmentIds
                .Join(vendorOrdersMap,
                    s => s.Id,
                    vo => vo.ShipmentId,
                    (s, vo) => new { s.OrderId, vo.Id, vo.Status, vo.IsVendorSeen })
                .ToDictionary(x => x.OrderId, x => new { x.Id, x.Status, x.IsVendorSeen });

            // Build Recent Orders DTO with Shipping Distribution
            var recentOrdersList = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => recentOrderIds.Contains(o.Id))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var recentOrders = recentOrdersList.Select(o =>
            {
                var vo = orderIdToVendorOrder.GetValueOrDefault(o.Id);

                // ✅ فلتر المنتجات بتاعة التاجر فقط
                var vendorItems = o.OrderItems
                    .Where(oi => productIds.Contains(oi.ProductId))
                    .ToList();

                // ✅ لو مافيش منتجات للتاجر في الأوردر ده، skip
                if (!vendorItems.Any())
                    return null;

                var vendorItemsSubTotal = vendorItems.Sum(oi => oi.Total);
                var orderSubTotal = o.OrderItems.Sum(oi => oi.Total);

                decimal vendorShippingShare = 0;
                if (orderSubTotal > 0)
                {
                    var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                    vendorShippingShare = o.ShippingCost * vendorPercentage;
                }

                var vendorTotalAmount = vendorItemsSubTotal + vendorShippingShare;

                return new RecentOrderDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer?.FullName ?? "",
                    VendorSubTotal = vendorItemsSubTotal,
                    VendorShippingShare = vendorShippingShare,
                    TotalAmount = vendorTotalAmount,
                    Status = o.Status.ToString(),
                    CreatedAt = o.CreatedAt,
                    IsVendorSeen = vo?.IsVendorSeen ?? false,
                    VendorOrderId = vo?.Id ?? 0,
                    VendorOrderStatus = vo != null ? (int)vo.Status : 0,
                    Items = vendorItems.Select(oi => new OrderItemSummaryDto
                    {
                        ProductId = oi.ProductId,
                        ProductNameAr = oi.Product.NameAr,
                        ProductNameEn = oi.Product.NameEn,
                        ProductImage = oi.Product.MainImage,
                        Quantity = oi.Quantity,
                        Price = oi.Product.Price,
                        UnitPrice = oi.UnitPrice,
                        Total = oi.Total
                    }).ToList()
                };
            }).Where(x => x != null).ToList();

            // ═══ 8. Top Selling Products ═══
            var topSelling = products
                .OrderByDescending(p => p.SalesCount)
                .Take(5)
                .Select(p => new ProductListDto
                {
                    Id = p.Id,
                    NameAr = p.NameAr,
                    NameEn = p.NameEn,
                    Price = p.Price,
                    MainImage = p.MainImage,
                    Stock = p.Stock,
                    Rating = p.Rating,
                    ReviewCount = p.ReviewCount,
                    IsActive = p.IsActive,
                    Status = (int)p.Status
                })
                .ToList();

            // ═══ 9. Low Stock Products ═══
            var lowStock = products
                .Where(p => p.Stock <= p.LowStockThreshold && p.Stock > 0)
                .OrderBy(p => p.Stock)
                .Take(5)
                .Select(p => new ProductListDto
                {
                    Id = p.Id,
                    NameAr = p.NameAr,
                    NameEn = p.NameEn,
                    Price = p.Price,
                    MainImage = p.MainImage,
                    Stock = p.Stock,
                    IsActive = p.IsActive,
                    Status = (int)p.Status
                })
                .ToList();

            // ✅ Get Commission Rate from User
            var user = await _context.Users.FindAsync(vendorId);
            var commissionRate = user?.CommissionRate ?? 10;

            var dashboard = new VendorDashboardDto
            {
                TotalProducts = totalProducts,
                ActiveProducts = activeProducts,
                PendingProducts = pendingProducts,
                RejectedProducts = rejectedProducts,
                OutOfStockProducts = outOfStockProducts,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                CompletedOrders = completedOrders,
                CancelledOrders = cancelledOrders,
                TotalRevenue = totalRevenue,
                ThisMonthRevenue = thisMonthRevenue,
                LastMonthRevenue = lastMonthRevenue,
                TotalReviews = totalReviews,
                AverageRating = Math.Round(averageRating, 1),
                TotalViews = totalViews,
                ThisMonthViews = 0,
                CommissionRate = commissionRate, // ✅ Add commission rate
                RecentOrders = recentOrders,
                TopSellingProducts = topSelling,
                LowStockProducts = lowStock
            };

            return ApiResponse<VendorDashboardDto>.SuccessResponse(dashboard);
        }

        public async Task<ApiResponse<List<VendorSalesReportDto>>> GetSalesReport(string vendorId, DateTime from, DateTime to)
        {
            var productIds = await _context.TbProducts
                .Where(p => p.VendorId == vendorId)
                .Select(p => p.Id)
                .ToListAsync();

            var orderItems = await _context.TbOrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)  // ✅ أضف ده
                .Where(oi => productIds.Contains(oi.ProductId) &&
                             oi.Order.CreatedAt >= from &&
                             oi.Order.CreatedAt <= to &&
                             oi.Order.Status != OrderStatus.Cancelled)
                .ToListAsync();

            var report = orderItems
                .GroupBy(oi => oi.Order.CreatedAt.Date)
                .Select(g => new VendorSalesReportDto
                {
                    Date = g.Key,
                    OrdersCount = g.Select(oi => oi.OrderId).Distinct().Count(),
                    Revenue = g.Sum(oi => oi.Product.Price * oi.Quantity),  // ✅ Product.Price
                    ProductsSold = g.Sum(oi => oi.Quantity)
                })
                .OrderBy(r => r.Date)
                .ToList();

            return ApiResponse<List<VendorSalesReportDto>>.SuccessResponse(report);
        }

        public async Task<PagedResponse<List<ProductListDto>>> GetVendorProducts(string vendorId, ProductFilterDto filter)
        {
            var query = _context.TbProducts
                .Include(p => p.Category)
                .Where(p => p.VendorId == vendorId)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(filter.Search))
            {
                var search = filter.Search.ToLower();
                query = query.Where(p =>
                    p.NameAr.ToLower().Contains(search) ||
                    p.NameEn.ToLower().Contains(search));
            }

            // Status Filter
            if (filter.Status.HasValue)
            {
                query = query.Where(p => p.Status == filter.Status.Value);
            }

            // Category Filter
            if (filter.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == filter.CategoryId.Value);
            }

            // Stock Filter
            if (filter.InStock.HasValue)
            {
                query = filter.InStock.Value
                    ? query.Where(p => p.Stock > 0)
                    : query.Where(p => p.Stock <= 0);
            }

            // Sorting
            query = filter.SortBy?.ToLower() switch
            {
                "price" => filter.SortDesc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "stock" => filter.SortDesc ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
                "sales" => filter.SortDesc ? query.OrderByDescending(p => p.SalesCount) : query.OrderBy(p => p.SalesCount),
                "rating" => filter.SortDesc ? query.OrderByDescending(p => p.Rating) : query.OrderBy(p => p.Rating),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            var totalCount = await query.CountAsync();

            var products = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(p => new ProductListDto
                {
                    Id = p.Id,
                    NameAr = p.NameAr,
                    NameEn = p.NameEn,
                    Price = p.Price,
                    OriginalPrice = p.OriginalPrice,
                    CostPrice = p.CostPrice ?? 0,
                    MainImage = p.MainImage,
                    Stock = p.Stock,
                    Rating = p.Rating,
                    ReviewCount = p.ReviewCount,
                    CategoryNameAr = p.Category.NameAr,
                    CategoryNameEn = p.Category.NameEn,
                    IsFeatured = p.IsFeatured,
                    IsActive = p.IsActive,
                    Status = (int)p.Status
                })
                .ToListAsync();

            return PagedResponse<List<ProductListDto>>.SuccessResponse(products, filter.Page, filter.PageSize, totalCount);
        }
    }
}