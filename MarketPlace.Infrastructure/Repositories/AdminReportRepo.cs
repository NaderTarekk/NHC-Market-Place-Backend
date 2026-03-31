using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class AdminReportRepo : IAdminReport
    {
        private readonly MarketPlaceDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminReportRepo(MarketPlaceDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // ═══════════════════════════════════════════════
        // DASHBOARD
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<AdminDashboardDto>> GetDashboard()
        {
            var today = DateTime.UtcNow.Date;
            var weekStart = today.AddDays(-(int)today.DayOfWeek);
            var monthStart = new DateTime(today.Year, today.Month, 1);

            var users = await _userManager.Users.ToListAsync();
            var orders = await _context.TbOrders.ToListAsync();
            var products = await _context.TbProducts.ToListAsync();
            var reviews = await _context.TbReviews.ToListAsync();
            var promoCodes = await _context.TbPromoCodes.ToListAsync();

            // Users Stats
            var totalUsers = users.Count;
            var bannedUsers = users.Count(u => u.IsBanned);
            var activeUsers = users.Count(u => !u.IsBanned);
            var newUsersToday = users.Count(u => u.CreatedAt.Date == today);
            var newUsersThisWeek = users.Count(u => u.CreatedAt >= weekStart);
            var newUsersThisMonth = users.Count(u => u.CreatedAt >= monthStart);

            // Vendors
            var vendors = new List<ApplicationUser>();
            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Vendor"))
                    vendors.Add(user);
            }

            // Products Stats
            var totalProducts = products.Count;
            var activeProducts = products.Count(p => p.Status == ProductStatus.Approved && p.IsActive);
            var pendingProducts = products.Count(p => p.Status == ProductStatus.Pending);
            var rejectedProducts = products.Count(p => p.Status == ProductStatus.Rejected);
            var outOfStockProducts = products.Count(p => p.Stock == 0);

            // Orders Stats - ✅ استخدم Enum
            var totalOrders = orders.Count;
            var pendingOrders = orders.Count(o => o.Status == OrderStatus.Pending);
            var processingOrders = orders.Count(o => o.Status == OrderStatus.Processing);
            var shippedOrders = orders.Count(o => o.Status == OrderStatus.Shipped);
            var deliveredOrders = orders.Count(o => o.Status == OrderStatus.Delivered);
            var cancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled);

            // Revenue Stats - ✅ استخدم Enum
            var completedOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();
            var totalRevenue = completedOrders.Sum(o => o.Total);
            var revenueToday = completedOrders.Where(o => o.CreatedAt.Date == today).Sum(o => o.Total);
            var revenueThisWeek = completedOrders.Where(o => o.CreatedAt >= weekStart).Sum(o => o.Total);
            var revenueThisMonth = completedOrders.Where(o => o.CreatedAt >= monthStart).Sum(o => o.Total);
            var avgOrderValue = completedOrders.Any() ? completedOrders.Average(o => o.Total) : 0;

            // Reviews
            var totalReviews = reviews.Count;
            var avgRating = reviews.Any() ? reviews.Average(r => r.Rating) : 0;

            // Promo Codes
            var totalPromoCodes = promoCodes.Count;
            var activePromoCodes = promoCodes.Count(p => p.IsActive);
            var promoUsages = await _context.TbPromoCodeUsages.ToListAsync();
            var totalDiscountGiven = promoUsages.Sum(u => u.DiscountAmount);

            // Top Selling Products
            var orderItems = await _context.TbOrderItems
                .Include(oi => oi.Product)
                .ToListAsync();

            var topSellingProducts = orderItems
                .GroupBy(oi => oi.ProductId)
                .Select(g => new TopSellingProductDto
                {
                    Id = g.Key,
                    NameAr = g.First().Product?.NameAr ?? "",
                    NameEn = g.First().Product?.NameEn ?? "",
                    MainImage = g.First().Product?.MainImage,
                    Price = g.First().Product?.Price ?? 0,
                    TotalSold = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Quantity * oi.UnitPrice)
                })
                .OrderByDescending(p => p.TotalSold)
                .Take(5)
                .ToList();

            // Top Vendors
            var topVendors = products
                .Where(p => p.VendorId != null)
                .GroupBy(p => p.VendorId)
                .Select(g =>
                {
                    var vendor = users.FirstOrDefault(u => u.Id == g.Key);
                    var vendorProductIds = g.Select(p => p.Id).ToList();
                    var vendorOrders = orderItems.Where(oi => vendorProductIds.Contains(oi.ProductId)).ToList();

                    return new TopVendorDto
                    {
                        Id = g.Key!,
                        FullName = vendor?.FullName ?? "Unknown",
                        Email = vendor?.Email,
                        TotalProducts = g.Count(),
                        TotalOrders = vendorOrders.Select(oi => oi.OrderId).Distinct().Count(),
                        TotalRevenue = vendorOrders.Sum(oi => oi.Quantity * oi.UnitPrice)
                    };
                })
                .OrderByDescending(v => v.TotalRevenue)
                .Take(5)
                .ToList();

            // Revenue Chart (Last 7 days)
            var revenueChart = Enumerable.Range(0, 7)
                .Select(i =>
                {
                    var date = today.AddDays(-6 + i);
                    var dayOrders = completedOrders.Where(o => o.CreatedAt.Date == date).ToList();
                    return new RevenueChartDto
                    {
                        Date = date.ToString("MM/dd"),
                        Revenue = dayOrders.Sum(o => o.Total),
                        Orders = dayOrders.Count
                    };
                })
                .ToList();

            // Recent Activities
            var recentActivities = new List<RecentActivityDto>();

            var recentOrders = orders.OrderByDescending(o => o.CreatedAt).Take(3);
            foreach (var order in recentOrders)
            {
                recentActivities.Add(new RecentActivityDto
                {
                    Type = "Order",
                    Message = $"New order #{order.OrderNumber} - {order.Total:N0} SAR",
                    MessageAr = $"طلب جديد #{order.OrderNumber} - {order.Total:N0} ر.س",
                    CreatedAt = order.CreatedAt,
                    Icon = "fa-shopping-bag",
                    Color = "#3b82f6"
                });
            }

            var recentUsers = users.OrderByDescending(u => u.CreatedAt).Take(2);
            foreach (var user in recentUsers)
            {
                recentActivities.Add(new RecentActivityDto
                {
                    Type = "User",
                    Message = $"New user registered: {user.FullName}",
                    MessageAr = $"مستخدم جديد: {user.FullName}",
                    CreatedAt = user.CreatedAt,
                    Icon = "fa-user-plus",
                    Color = "#10b981"
                });
            }

            recentActivities = recentActivities.OrderByDescending(a => a.CreatedAt).Take(5).ToList();

            var dashboard = new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                BannedUsers = bannedUsers,
                NewUsersToday = newUsersToday,
                NewUsersThisWeek = newUsersThisWeek,
                NewUsersThisMonth = newUsersThisMonth,
                TotalVendors = vendors.Count,
                ActiveVendors = vendors.Count(v => !v.IsBanned),
                PendingVendors = 0,
                TotalProducts = totalProducts,
                ActiveProducts = activeProducts,
                PendingProducts = pendingProducts,
                RejectedProducts = rejectedProducts,
                OutOfStockProducts = outOfStockProducts,
                TotalOrders = totalOrders,
                PendingOrders = pendingOrders,
                ProcessingOrders = processingOrders,
                ShippedOrders = shippedOrders,
                DeliveredOrders = deliveredOrders,
                CancelledOrders = cancelledOrders,
                TotalRevenue = totalRevenue,
                RevenueToday = revenueToday,
                RevenueThisWeek = revenueThisWeek,
                RevenueThisMonth = revenueThisMonth,
                AverageOrderValue = avgOrderValue,
                TotalReviews = totalReviews,
                AverageRating = avgRating,
                TotalPromoCodes = totalPromoCodes,
                ActivePromoCodes = activePromoCodes,
                TotalDiscountGiven = totalDiscountGiven,
                RecentActivities = recentActivities,
                TopSellingProducts = topSellingProducts,
                TopVendors = topVendors,
                RevenueChart = revenueChart
            };

            return ApiResponse<AdminDashboardDto>.SuccessResponse(dashboard);
        }

        // ═══════════════════════════════════════════════
        // USERS MANAGEMENT
        // ═══════════════════════════════════════════════
        public async Task<PagedResponse<List<AdminUserDto>>> GetUsers(UserFilterDto filter)
        {
            var users = _userManager.Users.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(filter.Search))
            {
                var search = filter.Search.ToLower();
                users = users.Where(u =>
                    u.FullName.ToLower().Contains(search) ||
                    (u.Email != null && u.Email.ToLower().Contains(search)) ||
                    (u.PhoneNumber != null && u.PhoneNumber.Contains(search)));
            }

            // Role Filter - تطبيقه على الـ Query مباشرة
            if (!string.IsNullOrEmpty(filter.Role) && filter.Role != "All")
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(filter.Role);
                var userIdsInRole = usersInRole.Select(u => u.Id).ToHashSet();
                users = users.Where(u => userIdsInRole.Contains(u.Id));
            }

            // Status Filter
            if (filter.Status == "Active")
                users = users.Where(u => !u.IsBanned);
            else if (filter.Status == "Banned")
                users = users.Where(u => u.IsBanned);

            // Sorting
            users = filter.SortBy?.ToLower() switch
            {
                "name" => filter.SortDesc ? users.OrderByDescending(u => u.FullName) : users.OrderBy(u => u.FullName),
                "email" => filter.SortDesc ? users.OrderByDescending(u => u.Email) : users.OrderBy(u => u.Email),
                _ => filter.SortDesc ? users.OrderByDescending(u => u.CreatedAt) : users.OrderBy(u => u.CreatedAt)
            };

            var totalCount = await users.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);

            var pagedUsers = await users
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var result = new List<AdminUserDto>();

            foreach (var user in pagedUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var role = roles.FirstOrDefault() ?? "Customer";

                var userOrders = await _context.TbOrders
                    .Where(o => o.CustomerId == user.Id)
                    .ToListAsync();

                var userReviews = await _context.TbReviews
                    .Where(r => r.UserId == user.Id)
                    .CountAsync();

                var dto = new AdminUserDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = role,
                    IsActive = !user.IsBanned,
                    IsBanned = user.IsBanned,
                    BanReason = user.BanReason,
                    BannedAt = user.BannedAt,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    TotalOrders = userOrders.Count,
                    TotalSpent = userOrders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.Total),
                    TotalReviews = userReviews
                };

                if (role == "Vendor")
                {
                    var vendorProducts = await _context.TbProducts
                        .Where(p => p.VendorId == user.Id)
                        .ToListAsync();

                    var productIds = vendorProducts.Select(p => p.Id).ToList();
                    var vendorOrderItems = await _context.TbOrderItems
                        .Where(oi => productIds.Contains(oi.ProductId))
                        .ToListAsync();

                    dto.TotalProducts = vendorProducts.Count;
                    dto.TotalEarnings = vendorOrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);
                }

                result.Add(dto);
            }

            // ✅ الطريقة الصحيحة
            return new PagedResponse<List<AdminUserDto>>
            {
                Success = true,
                Data = result,
                Pagination = new PaginationInfo
                {
                    CurrentPage = filter.Page,
                    PageSize = filter.PageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPrevious = filter.Page > 1,
                    HasNext = filter.Page < totalPages
                }
            };
        }

        public async Task<ApiResponse<AdminUserDto>> GetUserById(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse<AdminUserDto>.FailureResponse("User not found");

            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Customer";

            var userOrders = await _context.TbOrders
                .Where(o => o.CustomerId == user.Id)
                .ToListAsync();

            var userReviews = await _context.TbReviews
                .Where(r => r.UserId == user.Id)
                .CountAsync();

            var dto = new AdminUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = role,
                IsActive = !user.IsBanned,
                IsBanned = user.IsBanned,
                BanReason = user.BanReason,
                BannedAt = user.BannedAt,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                TotalOrders = userOrders.Count,
                TotalSpent = userOrders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.Total),
                TotalReviews = userReviews
            };

            if (role == "Vendor")
            {
                var vendorProducts = await _context.TbProducts
                    .Where(p => p.VendorId == user.Id)
                    .CountAsync();

                dto.TotalProducts = vendorProducts;
            }

            return ApiResponse<AdminUserDto>.SuccessResponse(dto);
        }

        public async Task<ApiResponse> UpdateUser(string userId, UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse.FailureResponse("User not found");

            if (!string.IsNullOrEmpty(dto.FullName))
                user.FullName = dto.FullName;

            if (!string.IsNullOrEmpty(dto.Email))
                user.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return ApiResponse.FailureResponse("Failed to update user");

            return ApiResponse.SuccessResponse("User updated successfully");
        }

        public async Task<ApiResponse> BanUser(string userId, BanUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse.FailureResponse("User not found");

            user.IsBanned = true;
            user.BanReason = dto.Reason;
            user.BannedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return ApiResponse.FailureResponse("Failed to ban user");

            return ApiResponse.SuccessResponse("User banned successfully");
        }

        public async Task<ApiResponse> UnbanUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse.FailureResponse("User not found");

            user.IsBanned = false;
            user.BanReason = null;
            user.BannedAt = null;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return ApiResponse.FailureResponse("Failed to unban user");

            return ApiResponse.SuccessResponse("User unbanned successfully");
        }

        public async Task<ApiResponse> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse.FailureResponse("User not found");

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return ApiResponse.FailureResponse("Failed to delete user");

            return ApiResponse.SuccessResponse("User deleted successfully");
        }

        public async Task<ApiResponse> ChangeUserRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return ApiResponse.FailureResponse("User not found");

            if (!await _roleManager.RoleExistsAsync(newRole))
                return ApiResponse.FailureResponse($"Role '{newRole}' does not exist");

            var currentRoles = await _userManager.GetRolesAsync(user);

            // 1) Update Identity Roles
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
                return ApiResponse.FailureResponse(string.Join(", ", removeResult.Errors.Select(e => e.Description)));

            var addResult = await _userManager.AddToRoleAsync(user, newRole);
            if (!addResult.Succeeded)
                return ApiResponse.FailureResponse(string.Join(", ", addResult.Errors.Select(e => e.Description)));

            // 2) Update custom Role column
            user.Role = newRole;

            // ✅ 3) إذا كان الـ Role الجديد مش Vendor، امسح بيانات الـ Vendor
            if (newRole != "Vendor")
            {
                user.BusinessName = null;
                user.CommercialRegistration = null;
                user.TaxNumber = null;
                user.BusinessAddress = null;
                user.IsApproved = false;
            }

            var updateUserResult = await _userManager.UpdateAsync(user);
            if (!updateUserResult.Succeeded)
                return ApiResponse.FailureResponse(string.Join(", ", updateUserResult.Errors.Select(e => e.Description)));

            return ApiResponse.SuccessResponse("User role changed successfully");
        }



        // ═══════════════════════════════════════════════
        // SALES REPORT
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<SalesReportSummaryDto>> GetSalesReport(SalesReportFilterDto filter)
        {
            var from = filter.From ?? DateTime.UtcNow.AddDays(-30);
            var to = filter.To ?? DateTime.UtcNow;

            var orders = await _context.TbOrders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CreatedAt >= from && o.CreatedAt <= to && o.Status != OrderStatus.Cancelled)
                .ToListAsync();

            // Filter by vendor
            if (!string.IsNullOrEmpty(filter.VendorId))
            {
                var vendorProductIds = await _context.TbProducts
                    .Where(p => p.VendorId == filter.VendorId)
                    .Select(p => p.Id)
                    .ToListAsync();

                orders = orders.Where(o => o.OrderItems.Any(oi => vendorProductIds.Contains(oi.ProductId))).ToList();
            }

            // Filter by category
            if (filter.CategoryId.HasValue)
            {
                orders = orders.Where(o => o.OrderItems.Any(oi => oi.Product?.CategoryId == filter.CategoryId)).ToList();
            }

            // Group data
            var groupedData = filter.GroupBy?.ToLower() switch
            {
                "week" => orders.GroupBy(o =>
                    o.CreatedAt.Date.AddDays(-(int)o.CreatedAt.DayOfWeek)),

                "month" => orders.GroupBy(o =>
                    new DateTime(o.CreatedAt.Year, o.CreatedAt.Month, 1)),

                _ => orders.GroupBy(o => o.CreatedAt.Date)
            };


            var reportData = new List<SalesReportDto>();

            foreach (var group in groupedData)
            {
                var groupOrders = group.ToList();
                var revenue = groupOrders.Sum(o => o.Total);
                var discount = groupOrders.Sum(o => o.Discount);

                reportData.Add(new SalesReportDto
                {
                    Period = filter.GroupBy?.ToLower() switch
                    {
                        "week" => $"Week {((dynamic)group.Key).Week}, {((dynamic)group.Key).Year}",
                        "month" => new DateTime(((dynamic)group.Key).Year, ((dynamic)group.Key).Month, 1).ToString("MMM yyyy"),
                        _ => ((DateTime)group.Key).ToString("yyyy-MM-dd")
                    },
                    Date = filter.GroupBy?.ToLower() switch
                    {
                        "week" => GetFirstDayOfWeek(((dynamic)group.Key).Year, ((dynamic)group.Key).Week),
                        "month" => new DateTime(((dynamic)group.Key).Year, ((dynamic)group.Key).Month, 1),
                        _ => (DateTime)group.Key
                    },
                    OrdersCount = groupOrders.Count,
                    ProductsSold = groupOrders.Sum(o => o.OrderItems.Sum(oi => oi.Quantity)),
                    Revenue = revenue,
                    Discount = discount,
                    NetRevenue = revenue - discount,
                    AverageOrderValue = groupOrders.Any() ? groupOrders.Average(o => o.Total) : 0
                });
            }

            reportData = reportData.OrderBy(r => r.Date).ToList();

            // Calculate growth
            var previousPeriodFrom = from.AddDays(-(to - from).Days);
            var previousOrders = await _context.TbOrders
                .Where(o => o.CreatedAt >= previousPeriodFrom && o.CreatedAt < from && o.Status != OrderStatus.Cancelled)
                .SumAsync(o => o.Total);

            var currentTotal = orders.Sum(o => o.Total);
            var growth = previousOrders > 0 ? ((currentTotal - previousOrders) / previousOrders) * 100 : 0;

            var summary = new SalesReportSummaryDto
            {
                TotalRevenue = currentTotal,
                TotalDiscount = orders.Sum(o => o.Discount),
                NetRevenue = currentTotal - orders.Sum(o => o.Discount),
                TotalOrders = orders.Count,
                TotalProductsSold = orders.Sum(o => o.OrderItems.Sum(oi => oi.Quantity)),
                AverageOrderValue = orders.Any() ? orders.Average(o => o.Total) : 0,
                GrowthPercentage = (decimal)growth,
                Data = reportData
            };

            return ApiResponse<SalesReportSummaryDto>.SuccessResponse(summary);
        }

        // ═══════════════════════════════════════════════
        // INVENTORY REPORT
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<InventoryReportDto>> GetInventoryReport()
        {
            var products = await _context.TbProducts
                .Include(p => p.Vendor)
                .Where(p => p.Status == ProductStatus.Approved)
                .ToListAsync();

            var items = products.Select(p => new InventoryItemDto
            {
                Id = p.Id,
                NameAr = p.NameAr,
                NameEn = p.NameEn,
                MainImage = p.MainImage,
                SKU = p.SKU,
                Stock = p.Stock,
                LowStockThreshold = (int)p.LowStockThreshold,
                Price = p.Price,
                CostPrice = p.CostPrice ?? 0,
                StockValue = p.Stock * (p.CostPrice ?? p.Price),
                Status = p.Stock == 0 ? "OutOfStock" : p.Stock <= p.LowStockThreshold ? "LowStock" : "InStock",
                VendorName = p.Vendor?.FullName,
                IsActive = p.IsActive
            }).ToList();

            var report = new InventoryReportDto
            {
                TotalProducts = products.Count,
                InStockProducts = products.Count(p => p.Stock > p.LowStockThreshold),
                LowStockProducts = products.Count(p => p.Stock > 0 && p.Stock <= p.LowStockThreshold),
                OutOfStockProducts = products.Count(p => p.Stock == 0),
                TotalInventoryValue = items.Sum(i => i.StockValue),
                Items = items.OrderBy(i => i.Stock).ToList()
            };

            return ApiResponse<InventoryReportDto>.SuccessResponse(report);
        }

        // MarketPlace.Infrastructure/Repositories/AdminReportRepo.cs
        // ✅ أضف الـ Methods دي في نهاية الكلاس

        // ═══════════════════════════════════════════════
        // VENDORS MANAGEMENT
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<List<VendorListDto>>> GetVendorsList()
        {
            var vendors = new List<VendorListDto>();
            var allUsers = await _userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Contains("Vendor")) continue;

                var products = await _context.TbProducts
                    .Where(p => p.VendorId == user.Id)
                    .ToListAsync();

                var productIds = products.Select(p => p.Id).ToList();

                var orderItems = await _context.TbOrderItems
                    .Where(oi => productIds.Contains(oi.ProductId))
                    .Include(oi => oi.Order)
                    .ToListAsync();

                var completedOrderItems = orderItems
                    .Where(oi => oi.Order.Status == OrderStatus.Delivered)
                    .ToList();

                var totalRevenue = completedOrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);
                var vendorEarnings = totalRevenue * (1 - (user.CommissionRate / 100));

                var settlements = await _context.TbSettlements
                    .Where(s => s.UserId == user.Id)
                    .SumAsync(s => s.Amount);

                vendors.Add(new VendorListDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    BusinessName = user.BusinessName,
                    CommissionRate = user.CommissionRate,
                    TotalProducts = products.Count,
                    TotalOrders = orderItems.Select(oi => oi.OrderId).Distinct().Count(),
                    TotalRevenue = totalRevenue,
                    PendingPayment = vendorEarnings - settlements,
                    CreatedAt = user.CreatedAt
                });
            }

            return ApiResponse<List<VendorListDto>>.SuccessResponse(
                vendors.OrderByDescending(v => v.TotalRevenue).ToList()
            );
        }

        public async Task<ApiResponse<VendorDetailedReportDto>> GetVendorDetails(string vendorId)
        {
            var vendor = await _userManager.FindByIdAsync(vendorId);
            if (vendor == null)
                return ApiResponse<VendorDetailedReportDto>.FailureResponse("Vendor not found");

            var roles = await _userManager.GetRolesAsync(vendor);
            if (!roles.Contains("Vendor"))
                return ApiResponse<VendorDetailedReportDto>.FailureResponse("User is not a vendor");

            var products = await _context.TbProducts
                .Where(p => p.VendorId == vendorId)
                .ToListAsync();

            var productIds = products.Select(p => p.Id).ToList();

            var orderItems = await _context.TbOrderItems
                .Where(oi => productIds.Contains(oi.ProductId))
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                .ToListAsync();

            var completedOrderItems = orderItems
                .Where(oi => oi.Order.Status == OrderStatus.Delivered)
                .ToList();

            var cancelledOrderItems = orderItems
                .Where(oi => oi.Order.Status == OrderStatus.Cancelled)
                .ToList();

            var totalRevenue = completedOrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);
            var adminEarnings = totalRevenue * (vendor.CommissionRate / 100);
            var vendorEarnings = totalRevenue - adminEarnings;

            var paidToVendor = await _context.TbSettlements
                .Where(s => s.UserId == vendorId)
                .SumAsync(s => s.Amount);

            var topProducts = orderItems
                .GroupBy(oi => oi.ProductId)
                .Select(g => new TopSellingProductDto
                {
                    Id = g.Key,
                    NameAr = g.First().Product?.NameAr ?? "",
                    NameEn = g.First().Product?.NameEn ?? "",
                    MainImage = g.First().Product?.MainImage,
                    Price = g.First().Product?.Price ?? 0,
                    TotalSold = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Quantity * oi.UnitPrice)
                })
                .OrderByDescending(p => p.TotalSold)
                .Take(5)
                .ToList();

            var orderBreakdown = completedOrderItems
                .GroupBy(oi => oi.OrderId)
                .Select(g =>
                {
                    var order = g.First().Order;
                    var orderTotal = g.Sum(oi => oi.Quantity * oi.UnitPrice);
                    var adminShare = orderTotal * (vendor.CommissionRate / 100);
                    var vendorShare = orderTotal - adminShare;

                    return new VendorOrderBreakdownDto
                    {
                        OrderId = order.Id,
                        OrderNumber = order.OrderNumber,
                        OrderDate = order.CreatedAt,
                        OrderTotal = orderTotal,
                        VendorShare = vendorShare,
                        AdminShare = adminShare,
                        IsPaidToVendor = false,
                        PaymentDate = null
                    };
                })
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var report = new VendorDetailedReportDto
            {
                Id = vendor.Id,
                FullName = vendor.FullName,
                Email = vendor.Email,
                PhoneNumber = vendor.PhoneNumber,
                CreatedAt = vendor.CreatedAt,
                IsBanned = vendor.IsBanned,
                BusinessName = vendor.BusinessName,
                CommercialRegistration = vendor.CommercialRegistration,
                TaxNumber = vendor.TaxNumber,
                BusinessAddress = vendor.BusinessAddress,
                CommissionRate = vendor.CommissionRate,
                TotalRevenue = totalRevenue,
                VendorEarnings = vendorEarnings,
                AdminEarnings = adminEarnings,
                PaidToVendor = paidToVendor,
                PendingPayment = vendorEarnings - paidToVendor,
                TotalProducts = products.Count,
                ActiveProducts = products.Count(p => p.Status == ProductStatus.Approved && p.IsActive),
                TotalOrders = orderItems.Select(oi => oi.OrderId).Distinct().Count(),
                CompletedOrders = completedOrderItems.Select(oi => oi.OrderId).Distinct().Count(),
                CancelledOrders = cancelledOrderItems.Select(oi => oi.OrderId).Distinct().Count(),
                TopSellingProducts = topProducts,
                OrderBreakdown = orderBreakdown
            };

            return ApiResponse<VendorDetailedReportDto>.SuccessResponse(report);
        }

        public async Task<ApiResponse> UpdateVendorCommissionRate(string vendorId, decimal commissionRate)
        {
            if (commissionRate < 0 || commissionRate > 100)
                return ApiResponse.FailureResponse("Commission rate must be between 0 and 100");

            var vendor = await _userManager.FindByIdAsync(vendorId);
            if (vendor == null)
                return ApiResponse.FailureResponse("Vendor not found");

            vendor.CommissionRate = commissionRate;
            var result = await _userManager.UpdateAsync(vendor);

            if (!result.Succeeded)
                return ApiResponse.FailureResponse("Failed to update commission rate");

            return ApiResponse.SuccessResponse("Commission rate updated successfully");
        }

        // ═══════════════════════════════════════════════
        // DELIVERY AGENTS MANAGEMENT
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<List<DeliveryAgentListDto>>> GetDeliveryAgentsList()
        {
            var agents = new List<DeliveryAgentListDto>();
            var allUsers = await _userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Contains("DeliveryAgent")) continue;

                var vendorOrders = await _context.TbVendorOrders
                    .Where(vo => vo.DeliveryAgentId == user.Id)
                    .ToListAsync();

                var activeOrders = vendorOrders.Count(vo =>
                    vo.Status == VendorOrderStatus.Assigned ||
                    vo.Status == VendorOrderStatus.PickedFromVendor ||
                    vo.Status == VendorOrderStatus.OutForDelivery);

                var completedOrders = vendorOrders.Count(vo => vo.Status == VendorOrderStatus.Delivered);

                var cashPending = vendorOrders
                    .Where(vo => vo.Status == VendorOrderStatus.Delivered &&
                                vo.DeliveryType == DeliveryType.DirectToCustomer &&
                                vo.IsCashCollected &&
                                !vo.IsSettled)
                    .Sum(vo => vo.TotalAmount);

                agents.Add(new DeliveryAgentListDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    ActiveOrders = activeOrders,
                    CompletedOrders = completedOrders,
                    CashPending = cashPending,
                    CreatedAt = user.CreatedAt
                });
            }

            return ApiResponse<List<DeliveryAgentListDto>>.SuccessResponse(
                agents.OrderByDescending(a => a.CashPending).ToList()
            );
        }

        public async Task<ApiResponse<DeliveryAgentReportDto>> GetDeliveryAgentDetails(string agentId)
        {
            var agent = await _userManager.FindByIdAsync(agentId);
            if (agent == null)
                return ApiResponse<DeliveryAgentReportDto>.FailureResponse("Agent not found");

            var roles = await _userManager.GetRolesAsync(agent);
            if (!roles.Contains("DeliveryAgent"))
                return ApiResponse<DeliveryAgentReportDto>.FailureResponse("User is not a delivery agent");

            var vendorOrders = await _context.TbVendorOrders
                .Where(vo => vo.DeliveryAgentId == agentId)
                .Include(vo => vo.Shipment)
                .ToListAsync();

            var activeOrders = vendorOrders.Count(vo =>
                vo.Status == VendorOrderStatus.Assigned ||
                vo.Status == VendorOrderStatus.PickedFromVendor ||
                vo.Status == VendorOrderStatus.OutForDelivery);

            var completedOrders = vendorOrders.Count(vo => vo.Status == VendorOrderStatus.Delivered);

            var directToCustomerOrders = vendorOrders
                .Where(vo => vo.DeliveryType == DeliveryType.DirectToCustomer &&
                            vo.Status == VendorOrderStatus.Delivered)
                .ToList();

            var totalCashCollected = directToCustomerOrders
                .Where(vo => vo.IsCashCollected)
                .Sum(vo => vo.TotalAmount);

            var cashSettled = directToCustomerOrders
                .Where(vo => vo.IsSettled)
                .Sum(vo => vo.TotalAmount);

            var cashPending = totalCashCollected - cashSettled;

            var lastSettlement = await _context.TbSettlements
                .Where(s => s.UserId == agentId)
                .OrderByDescending(s => s.SettlementDate)
                .FirstOrDefaultAsync();

            var orders = vendorOrders.Select(vo => new AgentOrderDto
            {
                VendorOrderId = vo.Id,
                VendorOrderBarcode = vo.VendorOrderBarcode,
                ShipmentBarcode = vo.Shipment?.ShipmentBarcode ?? "",
                CustomerName = vo.Shipment?.CustomerName ?? "",
                Amount = vo.TotalAmount,
                IsCashCollected = vo.IsCashCollected,
                IsSettled = vo.IsSettled,
                SettlementDate = vo.SettlementDate,
                Status = vo.Status
            }).OrderByDescending(o => o.VendorOrderId).ToList();

            var report = new DeliveryAgentReportDto
            {
                Id = agent.Id,
                FullName = agent.FullName,
                PhoneNumber = agent.PhoneNumber,
                CreatedAt = agent.CreatedAt,
                IsBanned = agent.IsBanned,
                ActiveOrders = activeOrders,
                CompletedOrders = completedOrders,
                TotalOrders = vendorOrders.Count,
                TotalCashCollected = totalCashCollected,
                CashSettled = cashSettled,
                CashPending = cashPending,
                LastSettlementDate = lastSettlement?.SettlementDate,
                Orders = orders
            };

            return ApiResponse<DeliveryAgentReportDto>.SuccessResponse(report);
        }

        public async Task<ApiResponse> MarkAgentCashAsCollected(int vendorOrderId)
        {
            var vendorOrder = await _context.TbVendorOrders.FindAsync(vendorOrderId);
            if (vendorOrder == null)
                return ApiResponse.FailureResponse("Order not found");

            if (vendorOrder.DeliveryType != DeliveryType.DirectToCustomer)
                return ApiResponse.FailureResponse("This order is not direct to customer");

            if (vendorOrder.Status != VendorOrderStatus.Delivered)
                return ApiResponse.FailureResponse("Order is not delivered yet");

            vendorOrder.IsCashCollected = true;
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Cash marked as collected");
        }

        public async Task<ApiResponse> SettleAgentCash(string agentId, decimal amount, string notes)
        {
            var agent = await _userManager.FindByIdAsync(agentId);
            if (agent == null)
                return ApiResponse.FailureResponse("Agent not found");

            var settlement = new Settlement
            {
                UserId = agentId,
                Amount = amount,
                SettlementDate = DateTime.UtcNow,
                Notes = notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.TbSettlements.Add(settlement);

            var pendingOrders = await _context.TbVendorOrders
                .Where(vo => vo.DeliveryAgentId == agentId &&
                            vo.IsCashCollected &&
                            !vo.IsSettled &&
                            vo.DeliveryType == DeliveryType.DirectToCustomer)
                .ToListAsync();

            var totalToSettle = amount;
            foreach (var order in pendingOrders)
            {
                if (totalToSettle >= order.TotalAmount)
                {
                    order.IsSettled = true;
                    order.SettlementDate = DateTime.UtcNow;
                    totalToSettle -= order.TotalAmount;
                }
                else
                {
                    break;
                }
            }

            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Settlement recorded successfully");
        }

        // ═══════════════════════════════════════════════
        // SHIPPING EMPLOYEES MANAGEMENT
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<List<ShippingEmployeeListDto>>> GetShippingEmployeesList()
        {
            var employees = new List<ShippingEmployeeListDto>();
            var allUsers = await _userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Contains("ShippingEmployee")) continue;

                var shipments = await _context.TbShipments.ToListAsync();

                var activePickups = shipments.Count(s =>
                    s.Status == ShipmentStatus.ReadyForPickup ||
                    s.Status == ShipmentStatus.Processing);

                var completedPickups = shipments.Count(s => s.Status == ShipmentStatus.Delivered);

                var cashPending = shipments
                    .Where(s => s.IsCashCollected && !s.IsSettled)
                    .Sum(s => s.TotalAmount);

                employees.Add(new ShippingEmployeeListDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    ActivePickups = activePickups,
                    CompletedPickups = completedPickups,
                    CashPending = cashPending,
                    CreatedAt = user.CreatedAt
                });
            }

            return ApiResponse<List<ShippingEmployeeListDto>>.SuccessResponse(
                employees.OrderByDescending(e => e.CashPending).ToList()
            );
        }

        public async Task<ApiResponse<ShippingEmployeeReportDto>> GetShippingEmployeeDetails(string employeeId)
        {
            var employee = await _userManager.FindByIdAsync(employeeId);
            if (employee == null)
                return ApiResponse<ShippingEmployeeReportDto>.FailureResponse("Employee not found");

            var roles = await _userManager.GetRolesAsync(employee);
            if (!roles.Contains("ShippingEmployee"))
                return ApiResponse<ShippingEmployeeReportDto>.FailureResponse("User is not a shipping employee");

            var shipments = await _context.TbShipments.ToListAsync();

            var activePickups = shipments.Count(s =>
                s.Status == ShipmentStatus.ReadyForPickup ||
                s.Status == ShipmentStatus.Processing);

            var completedPickups = shipments.Count(s => s.Status == ShipmentStatus.Delivered);

            var totalCashCollected = shipments
                .Where(s => s.IsCashCollected)
                .Sum(s => s.TotalAmount);

            var cashSettled = shipments
                .Where(s => s.IsSettled)
                .Sum(s => s.TotalAmount);

            var cashPending = totalCashCollected - cashSettled;

            var lastSettlement = await _context.TbSettlements
                .Where(s => s.UserId == employeeId)
                .OrderByDescending(s => s.SettlementDate)
                .FirstOrDefaultAsync();

            var pickups = shipments.Select(s => new EmployeePickupDto
            {
                ShipmentId = s.Id,
                ShipmentBarcode = s.ShipmentBarcode,
                CustomerName = s.CustomerName,
                Amount = s.TotalAmount,
                IsCashCollected = s.IsCashCollected,
                IsSettled = s.IsSettled,
                SettlementDate = s.SettlementDate,
                Status = s.Status
            }).OrderByDescending(p => p.ShipmentId).ToList();

            var report = new ShippingEmployeeReportDto
            {
                Id = employee.Id,
                FullName = employee.FullName,
                PhoneNumber = employee.PhoneNumber,
                CreatedAt = employee.CreatedAt,
                IsBanned = employee.IsBanned,
                ActivePickups = activePickups,
                CompletedPickups = completedPickups,
                TotalPickups = shipments.Count,
                TotalCashCollected = totalCashCollected,
                CashSettled = cashSettled,
                CashPending = cashPending,
                LastSettlementDate = lastSettlement?.SettlementDate,
                Pickups = pickups
            };

            return ApiResponse<ShippingEmployeeReportDto>.SuccessResponse(report);
        }

        public async Task<ApiResponse> MarkShipmentCashAsCollected(int shipmentId)
        {
            var shipment = await _context.TbShipments.FindAsync(shipmentId);
            if (shipment == null)
                return ApiResponse.FailureResponse("Shipment not found");

            if (shipment.Status != ShipmentStatus.Delivered)
                return ApiResponse.FailureResponse("Shipment is not delivered yet");

            shipment.IsCashCollected = true;
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Cash marked as collected");
        }

        public async Task<ApiResponse> SettleEmployeeCash(string employeeId, decimal amount, string notes)
        {
            var employee = await _userManager.FindByIdAsync(employeeId);
            if (employee == null)
                return ApiResponse.FailureResponse("Employee not found");

            var settlement = new Settlement
            {
                UserId = employeeId,
                Amount = amount,
                SettlementDate = DateTime.UtcNow,
                Notes = notes,
                CreatedAt = DateTime.UtcNow
            };

            _context.TbSettlements.Add(settlement);

            var pendingShipments = await _context.TbShipments
                .Where(s => s.IsCashCollected && !s.IsSettled)
                .ToListAsync();

            var totalToSettle = amount;
            foreach (var shipment in pendingShipments)
            {
                if (totalToSettle >= shipment.TotalAmount)
                {
                    shipment.IsSettled = true;
                    shipment.SettlementDate = DateTime.UtcNow;
                    totalToSettle -= shipment.TotalAmount;
                }
                else
                {
                    break;
                }
            }

            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Settlement recorded successfully");
        }

        // ═══════════════════════════════════════════════
        // FINANCIAL REPORTS
        // ═══════════════════════════════════════════════
        public async Task<ApiResponse<FinancialReportDto>> GetFinancialReport()
        {
            var completedOrders = await _context.TbOrders
                .Where(o => o.Status == OrderStatus.Delivered)
                .ToListAsync();

            var totalExpectedRevenue = completedOrders.Sum(o => o.Total);

            var vendorOrderItems = await _context.TbOrderItems
                .Include(oi => oi.Product)
                .ThenInclude(p => p.Vendor)
                .Include(oi => oi.Order)
                .Where(oi => oi.Order.Status == OrderStatus.Delivered)
                .ToListAsync();

            decimal vendorsExpectedRevenue = 0;
            foreach (var item in vendorOrderItems)
            {
                var itemTotal = item.Quantity * item.UnitPrice;
                var commissionRate = item.Product?.Vendor?.CommissionRate ?? 10;
                vendorsExpectedRevenue += itemTotal * (1 - (commissionRate / 100));
            }

            var adminExpectedRevenue = totalExpectedRevenue - vendorsExpectedRevenue;

            var agentCashCollected = await _context.TbVendorOrders
                .Where(vo => vo.IsCashCollected && vo.DeliveryType == DeliveryType.DirectToCustomer)
                .SumAsync(vo => vo.TotalAmount);

            var employeeCashCollected = await _context.TbShipments
                .Where(s => s.IsCashCollected)
                .SumAsync(s => s.TotalAmount);

            var totalCollectedRevenue = agentCashCollected + employeeCashCollected;

            var pendingFromAgents = await _context.TbVendorOrders
                .Where(vo => vo.IsCashCollected && !vo.IsSettled && vo.DeliveryType == DeliveryType.DirectToCustomer)
                .SumAsync(vo => vo.TotalAmount);

            var pendingFromEmployees = await _context.TbShipments
                .Where(s => s.IsCashCollected && !s.IsSettled)
                .SumAsync(s => s.TotalAmount);

            var vendorSettlements = await _context.TbSettlements
                .Include(s => s.User)
                .Where(s => s.User.Role == "Vendor")
                .SumAsync(s => s.Amount);

            var pendingToVendors = vendorsExpectedRevenue - vendorSettlements;

            var report = new FinancialReportDto
            {
                TotalExpectedRevenue = totalExpectedRevenue,
                AdminExpectedRevenue = adminExpectedRevenue,
                VendorsExpectedRevenue = vendorsExpectedRevenue,
                TotalCollectedRevenue = totalCollectedRevenue,
                AdminCollectedRevenue = agentCashCollected + employeeCashCollected,
                VendorsCollectedRevenue = vendorSettlements,
                PendingFromDeliveryAgents = pendingFromAgents,
                PendingFromShippingEmployees = pendingFromEmployees,
                PendingToVendors = pendingToVendors,
                Breakdown = new List<FinancialBreakdownDto>()
            };

            return ApiResponse<FinancialReportDto>.SuccessResponse(report);
        }

        public async Task<ApiResponse<List<SettlementDto>>> GetSettlementHistory(string? userId = null)
        {
            var query = _context.TbSettlements
                .Include(s => s.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(userId))
                query = query.Where(s => s.UserId == userId);

            var settlements = await query
                .OrderByDescending(s => s.SettlementDate)
                .Select(s => new SettlementDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    UserName = s.User.FullName,
                    UserRole = s.User.Role,
                    Amount = s.Amount,
                    SettlementDate = s.SettlementDate,
                    Notes = s.Notes ?? ""
                })
                .ToListAsync();

            return ApiResponse<List<SettlementDto>>.SuccessResponse(settlements);
        }

        public async Task<ApiResponse<List<VendorWithdrawalSummaryDto>>> GetVendorWithdrawalsSummary()
        {
            var vendors = new List<VendorWithdrawalSummaryDto>();
            var allUsers = await _userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (!roles.Contains("Vendor")) continue;

                // ✅ جيب Products
                var products = await _context.TbProducts
                    .Where(p => p.VendorId == user.Id)
                    .ToListAsync();

                var productIds = products.Select(p => p.Id).ToList();

                // ✅ جيب Order Items
                var orderItems = await _context.TbOrderItems
                    .Include(oi => oi.Order)
                    .Include(oi => oi.Product)
                    .Where(oi => productIds.Contains(oi.ProductId))
                    .ToListAsync();

                // ✅ احسب Total Revenue بنفس طريقة VendorDashboard
                // بس من الأوردرات المكتملة (Delivered)
                var deliveredItems = orderItems
                    .Where(oi => oi.Order.Status == OrderStatus.Delivered)
                    .ToList();

                // ✅ Group by Order عشان نحسب الـ Shipping Share
                var orderGroups = deliveredItems
                    .GroupBy(oi => oi.Order)
                    .ToList();

                decimal totalRevenue = 0;

                foreach (var orderGroup in orderGroups)
                {
                    var order = orderGroup.Key;

                    // ✅ Vendor Items في الأوردر ده
                    var vendorItemsSubTotal = orderGroup.Sum(oi => oi.Total);

                    // ✅ إجمالي الأوردر كله
                    var orderSubTotal = order.OrderItems.Sum(oi => oi.Total);

                    // ✅ احسب نصيب التاجر من الشحن
                    decimal vendorShippingShare = 0;
                    if (orderSubTotal > 0)
                    {
                        var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                        vendorShippingShare = order.ShippingCost * vendorPercentage;
                    }

                    // ✅ Total للتاجر في الأوردر ده = Items + Shipping Share
                    totalRevenue += vendorItemsSubTotal + vendorShippingShare;
                }

                // ✅ احسب أرباح التاجر بعد العمولة
                var adminEarnings = totalRevenue * (user.CommissionRate / 100);
                var vendorEarnings = totalRevenue - adminEarnings;

                // ✅ احسب المسحوب
                var totalWithdrawn = await _context.TbSettlements
                    .Where(s => s.UserId == user.Id)
                    .SumAsync(s => s.Amount);

                var availableForWithdrawal = vendorEarnings - totalWithdrawn;

                var lastWithdrawal = await _context.TbSettlements
                    .Where(s => s.UserId == user.Id)
                    .OrderByDescending(s => s.SettlementDate)
                    .FirstOrDefaultAsync();

                vendors.Add(new VendorWithdrawalSummaryDto
                {
                    VendorId = user.Id,
                    VendorName = user.FullName,
                    Email = user.Email,
                    BusinessName = user.BusinessName,
                    TotalEarnings = vendorEarnings,
                    TotalWithdrawn = totalWithdrawn,
                    AvailableForWithdrawal = availableForWithdrawal,
                    LastWithdrawalDate = lastWithdrawal?.SettlementDate
                });
            }

            return ApiResponse<List<VendorWithdrawalSummaryDto>>.SuccessResponse(
                vendors.OrderByDescending(v => v.AvailableForWithdrawal).ToList()
            );
        }

        public async Task<ApiResponse> CreateVendorWithdrawal(CreateVendorWithdrawalDto dto, string adminId)
        {
            // ✅ التحقق من وجود التاجر
            var vendor = await _userManager.FindByIdAsync(dto.VendorId);
            if (vendor == null)
                return ApiResponse.FailureResponse("Vendor not found");

            var roles = await _userManager.GetRolesAsync(vendor);
            if (!roles.Contains("Vendor"))
                return ApiResponse.FailureResponse("User is not a vendor");

            // ✅ حساب المتاح للسحب
            var products = await _context.TbProducts
                .Where(p => p.VendorId == dto.VendorId)
                .Select(p => p.Id)
                .ToListAsync();

            var completedOrderItems = await _context.TbOrderItems
                .Include(oi => oi.Order)
                .Where(oi => products.Contains(oi.ProductId) &&
                            oi.Order.Status == OrderStatus.Delivered)
                .ToListAsync();

            var totalRevenue = completedOrderItems.Sum(oi => oi.Quantity * oi.UnitPrice);

            // ✅ غيّر السطر ده - كان فيه خطأ في الحساب
            var adminEarnings = totalRevenue * (vendor.CommissionRate / 100);
            var vendorEarnings = totalRevenue - adminEarnings;

            var totalWithdrawn = await _context.TbSettlements
                .Where(s => s.UserId == dto.VendorId)
                .SumAsync(s => s.Amount);

            var availableForWithdrawal = vendorEarnings - totalWithdrawn;

            // ✅ التحقق من المبلغ
            if (dto.Amount <= 0)
                return ApiResponse.FailureResponse("Amount must be greater than zero");

            if (dto.Amount > availableForWithdrawal)
                return ApiResponse.FailureResponse(
                    $"Amount exceeds available balance. Available: {availableForWithdrawal:N2}"
                );

            // ✅ تسجيل عملية السحب
            var withdrawal = new Settlement
            {
                UserId = dto.VendorId,
                Amount = dto.Amount,
                SettlementDate = DateTime.UtcNow,
                Notes = dto.Notes ?? $"Withdrawal by admin",
                CreatedAt = DateTime.UtcNow
            };

            _context.TbSettlements.Add(withdrawal);
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("Withdrawal recorded successfully");
        }

        public async Task<ApiResponse<List<VendorWithdrawalHistoryDto>>> GetVendorWithdrawalHistory(string? vendorId = null)
        {
            var query = _context.TbSettlements
                .Include(s => s.User)
                .Where(s => s.User.Role == "Vendor")
                .AsQueryable();

            if (!string.IsNullOrEmpty(vendorId))
                query = query.Where(s => s.UserId == vendorId);

            var history = await query
                .OrderByDescending(s => s.SettlementDate)
                .Select(s => new VendorWithdrawalHistoryDto
                {
                    Id = s.Id,
                    VendorId = s.UserId,
                    VendorName = s.User.FullName,
                    Amount = s.Amount,
                    WithdrawalDate = s.SettlementDate,
                    AdminName = "Admin", // ✅ ممكن تضيف AdminId في Settlement entity لو عايز
                    Notes = s.Notes
                })
                .ToListAsync();

            return ApiResponse<List<VendorWithdrawalHistoryDto>>.SuccessResponse(history);
        }

        public async Task<ApiResponse<VendorPrintReportDto>> GetVendorPrintReport(string vendorId, VendorReportFilterDto filter)
        {
            var vendor = await _userManager.FindByIdAsync(vendorId);
            if (vendor == null)
                return ApiResponse<VendorPrintReportDto>.FailureResponse("Vendor not found");

            var roles = await _userManager.GetRolesAsync(vendor);
            if (!roles.Contains("Vendor"))
                return ApiResponse<VendorPrintReportDto>.FailureResponse("User is not a vendor");

            // ✅ تحديد الفترة
            var fromDate = filter.From ?? DateTime.UtcNow.AddYears(-1);
            var toDate = filter.To ?? DateTime.UtcNow;

            // ✅ جلب المنتجات
            var products = await _context.TbProducts
                .Where(p => p.VendorId == vendorId)
                .ToListAsync();

            var productIds = products.Select(p => p.Id).ToList();

            // ✅ جلب الطلبات
            var orderItemsQuery = _context.TbOrderItems
                .Include(oi => oi.Order)
                    .ThenInclude(o => o.Customer)
                .Include(oi => oi.Product)
                .Where(oi => productIds.Contains(oi.ProductId) &&
                             oi.Order.CreatedAt >= fromDate &&
                             oi.Order.CreatedAt <= toDate);

            // ✅ فلترة حسب الحالة
            if (!string.IsNullOrEmpty(filter.Status) && filter.Status != "All")
            {
                orderItemsQuery = filter.Status switch
                {
                    "Completed" => orderItemsQuery.Where(oi => oi.Order.Status == OrderStatus.Delivered),
                    "Pending" => orderItemsQuery.Where(oi => oi.Order.Status == OrderStatus.Pending ||
                                                              oi.Order.Status == OrderStatus.Processing ||
                                                              oi.Order.Status == OrderStatus.Shipped),
                    "Cancelled" => orderItemsQuery.Where(oi => oi.Order.Status == OrderStatus.Cancelled),
                    _ => orderItemsQuery
                };
            }

            var orderItems = await orderItemsQuery.ToListAsync();

            // ✅ تجميع الطلبات
            var ordersGrouped = orderItems
                .GroupBy(oi => oi.Order)
                .Select(g =>
                {
                    var order = g.Key;
                    var vendorItems = g.ToList();
                    var vendorItemsSubTotal = vendorItems.Sum(oi => oi.Total);
                    var orderSubTotal = order.OrderItems.Sum(oi => oi.Total);

                    decimal vendorShippingShare = 0;
                    if (orderSubTotal > 0)
                    {
                        var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                        vendorShippingShare = order.ShippingCost * vendorPercentage;
                    }

                    var vendorTotalAmount = vendorItemsSubTotal + vendorShippingShare;
                    var adminShare = vendorTotalAmount * (vendor.CommissionRate / 100);
                    var vendorShare = vendorTotalAmount - adminShare;

                    return new VendorOrderReportDto
                    {
                        OrderId = order.Id,
                        OrderNumber = order.OrderNumber,
                        OrderDate = order.CreatedAt,
                        CustomerName = order.Customer?.FullName ?? "N/A",
                        CustomerPhone = order.Customer?.PhoneNumber,
                        Status = order.Status.ToString(),
                        StatusAr = GetStatusArabic(order.Status),
                        ItemsTotal = vendorItemsSubTotal,
                        ShippingShare = vendorShippingShare,
                        TotalAmount = vendorTotalAmount,
                        VendorShare = vendorShare,
                        AdminShare = adminShare,
                        Items = vendorItems.Select(oi => new VendorOrderItemDto
                        {
                            ProductId = oi.ProductId,
                            ProductNameAr = oi.Product?.NameAr ?? oi.ProductNameAr,
                            ProductNameEn = oi.Product?.NameEn ?? oi.ProductNameEn,
                            Quantity = oi.Quantity,
                            UnitPrice = oi.UnitPrice,
                            Total = oi.Total,
                            SelectedSize = oi.SelectedSize,
                            SelectedColor = oi.SelectedColor
                        }).ToList()
                    };
                })
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            // ✅ حساب الإجماليات (بدون الملغية)
            var completedOrders = ordersGrouped.Where(o => o.Status != "Cancelled").ToList();
            var totalRevenue = completedOrders.Sum(o => o.TotalAmount);
            var totalVendorEarnings = completedOrders.Sum(o => o.VendorShare);
            var totalAdminEarnings = completedOrders.Sum(o => o.AdminShare);

            // ✅ المسحوبات
            var totalWithdrawn = await _context.TbSettlements
                .Where(s => s.UserId == vendorId)
                .SumAsync(s => s.Amount);

            // ✅ الملخص الشهري
            var monthlyRevenue = completedOrders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new MonthlyRevenueDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                    OrdersCount = g.Count(),
                    Revenue = g.Sum(o => o.TotalAmount),
                    VendorEarnings = g.Sum(o => o.VendorShare),
                    AdminEarnings = g.Sum(o => o.AdminShare)
                })
                .OrderByDescending(m => m.Year)
                .ThenByDescending(m => m.Month)
                .ToList();

            var report = new VendorPrintReportDto
            {
                // معلومات التاجر
                VendorId = vendor.Id,
                FullName = vendor.FullName,
                Email = vendor.Email,
                PhoneNumber = vendor.PhoneNumber,
                CreatedAt = vendor.CreatedAt,
                NationalId = vendor.NationalId,

                // معلومات المتجر
                BusinessName = vendor.BusinessName,
                CommercialRegistration = vendor.CommercialRegistration,
                TaxNumber = vendor.TaxNumber,
                BusinessAddress = vendor.BusinessAddress,
                CommissionRate = vendor.CommissionRate,

                // الإحصائيات
                TotalProducts = products.Count,
                ActiveProducts = products.Count(p => p.Status == ProductStatus.Approved && p.IsActive),
                TotalOrders = ordersGrouped.Count,
                CompletedOrders = ordersGrouped.Count(o => o.Status == "Delivered"),
                CancelledOrders = ordersGrouped.Count(o => o.Status == "Cancelled"),

                // المالية
                TotalRevenue = totalRevenue,
                VendorEarnings = totalVendorEarnings,
                AdminEarnings = totalAdminEarnings,
                TotalWithdrawn = totalWithdrawn,
                PendingPayment = totalVendorEarnings - totalWithdrawn,

                // الفترة
                ReportFrom = fromDate,
                ReportTo = toDate,

                // البيانات
                Orders = ordersGrouped,
                MonthlyRevenue = monthlyRevenue
            };

            return ApiResponse<VendorPrintReportDto>.SuccessResponse(report);
        }

        private string GetStatusArabic(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "قيد الانتظار",
                OrderStatus.Processing => "قيد التجهيز",
                OrderStatus.Shipped => "تم الشحن",
                OrderStatus.Delivered => "تم التسليم",
                OrderStatus.Cancelled => "ملغي",
                _ => status.ToString()
            };
        }

        // ═══════════════════════════════════════════════
        // EXPORT (Placeholder - implement with library like EPPlus)
        // ═══════════════════════════════════════════════
        public Task<byte[]> ExportUsersToExcel(UserFilterDto filter)
        {
            throw new NotImplementedException();
        }

        public Task<byte[]> ExportSalesReportToExcel(SalesReportFilterDto filter)
        {
            throw new NotImplementedException();
        }

        // Helper methods
        private static int GetWeekOfYear(DateTime date)
        {
            var cal = System.Globalization.CultureInfo.CurrentCulture.Calendar;
            return cal.GetWeekOfYear(date, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
        }

        private static DateTime GetFirstDayOfWeek(int year, int week)
        {
            var jan1 = new DateTime(year, 1, 1);
            var daysOffset = DayOfWeek.Monday - jan1.DayOfWeek;
            var firstMonday = jan1.AddDays(daysOffset);
            return firstMonday.AddDays((week - 1) * 7);
        }
    }
}
