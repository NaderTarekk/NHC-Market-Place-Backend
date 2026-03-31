using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class ReturnRepo : IReturnService
    {
        private readonly MarketPlaceDbContext _context;

        public ReturnRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        #region Customer

        public async Task<ApiResponse<ReturnRequestDetailsDto>> CreateReturnRequest(string customerId, CreateReturnRequestDto dto)
        {
            // التحقق من الطلب
            var order = await _context.TbOrders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Vendor)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId && o.CustomerId == customerId);

            if (order == null)
                return ApiResponse<ReturnRequestDetailsDto>.FailureResponse("الطلب غير موجود");

            // التحقق من حالة الطلب (لازم يكون Delivered)
            if (order.Status != OrderStatus.Delivered)
                return ApiResponse<ReturnRequestDetailsDto>.FailureResponse("لا يمكن إرجاع طلب لم يتم تسليمه بعد");

            // التحقق من فترة الإرجاع (14 يوم مثلاً)
            var returnWindow = 14;
            if (order.DeliveredAt.HasValue && order.DeliveredAt.Value.AddDays(returnWindow) < DateTime.UtcNow)
                return ApiResponse<ReturnRequestDetailsDto>.FailureResponse($"انتهت فترة الإرجاع ({returnWindow} يوم من تاريخ التسليم)");

            // التحقق من المنتجات
            if (dto.Items == null || !dto.Items.Any())
                return ApiResponse<ReturnRequestDetailsDto>.FailureResponse("يجب اختيار منتج واحد على الأقل للإرجاع");

            // التحقق من صحة المنتجات
            foreach (var item in dto.Items)
            {
                var orderItem = order.OrderItems.FirstOrDefault(oi => oi.Id == item.OrderItemId);
                if (orderItem == null)
                    return ApiResponse<ReturnRequestDetailsDto>.FailureResponse("المنتج غير موجود في الطلب");

                if (item.Quantity <= 0 || item.Quantity > orderItem.Quantity)
                    return ApiResponse<ReturnRequestDetailsDto>.FailureResponse($"الكمية غير صحيحة للمنتج {orderItem.ProductNameAr}");

                // التحقق من عدم وجود طلب إرجاع سابق لنفس المنتج
                var existingReturn = await _context.TbReturnItems
                    .Include(ri => ri.ReturnRequest)
                    .AnyAsync(ri => ri.OrderItemId == item.OrderItemId &&
                                   ri.ReturnRequest.Status != ReturnStatus.Cancelled &&
                                   ri.ReturnRequest.Status != ReturnStatus.AdminRejected &&
                                   ri.ReturnRequest.Status != ReturnStatus.VendorRejected);

                if (existingReturn)
                    return ApiResponse<ReturnRequestDetailsDto>.FailureResponse($"يوجد طلب إرجاع سابق للمنتج {orderItem.ProductNameAr}");
            }

            // إنشاء طلب الإرجاع
            var returnRequest = new ReturnRequest
            {
                ReturnBarcode = await GenerateReturnBarcode(),
                OrderId = dto.OrderId,
                CustomerId = customerId,
                Reason = dto.Reason,
                ReasonDetails = dto.ReasonDetails,
                Images = dto.Images ?? new List<string>(),
                Status = ReturnStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // حساب المبلغ الإجمالي
            decimal totalAmount = 0;

            foreach (var item in dto.Items)
            {
                var orderItem = order.OrderItems.First(oi => oi.Id == item.OrderItemId);
                var itemTotal = orderItem.UnitPrice * item.Quantity;
                totalAmount += itemTotal;

                // بناء VariantInfo من الـ OrderItem
                var variantInfo = "";
                if (!string.IsNullOrEmpty(orderItem.SelectedSize))
                    variantInfo += $"Size: {orderItem.SelectedSize}";
                if (!string.IsNullOrEmpty(orderItem.SelectedColor))
                    variantInfo += string.IsNullOrEmpty(variantInfo) ? $"Color: {orderItem.SelectedColor}" : $", Color: {orderItem.SelectedColor}";

                var returnItem = new ReturnItem
                {
                    OrderItemId = item.OrderItemId,
                    ProductId = orderItem.ProductId,
                    ProductNameAr = orderItem.ProductNameAr,
                    ProductNameEn = orderItem.ProductNameEn,
                    ProductImage = orderItem.ProductImage,
                    VariantInfo = string.IsNullOrEmpty(variantInfo) ? null : variantInfo,
                    Quantity = item.Quantity,
                    OriginalQuantity = orderItem.Quantity,
                    UnitPrice = orderItem.UnitPrice,
                    Total = itemTotal,
                    VendorId = orderItem.VendorId
                };

                returnRequest.Items.Add(returnItem);
            }

            // حساب خصم الشحن (التاجر يتحمله)
            var shippingDeduction = order.ShippingCost;
            returnRequest.RefundAmount = totalAmount;
            returnRequest.ShippingDeduction = shippingDeduction;
            returnRequest.TotalRefund = totalAmount; // العميل ياخد كامل المبلغ بدون خصم الشحن

            // لو كل المنتجات من تاجر واحد
            var vendorIds = returnRequest.Items.Select(i => i.VendorId).Distinct().ToList();
            if (vendorIds.Count == 1)
            {
                returnRequest.VendorId = vendorIds.First();
            }

            _context.TbReturnRequests.Add(returnRequest);

            // تحديث حالة الطلب الأصلي
            order.Status = OrderStatus.Returned;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // جلب التفاصيل الكاملة
            return await GetReturnDetails(returnRequest.Id);
        }

        public async Task<ApiResponse<List<ReturnRequestListDto>>> GetCustomerReturns(string customerId)
        {
            var returns = await _context.TbReturnRequests
                .Include(r => r.Order)
                    .ThenInclude(o => o.Customer)
                .Include(r => r.Items)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReturnRequestListDto
                {
                    Id = r.Id,
                    ReturnBarcode = r.ReturnBarcode,
                    OrderNumber = r.Order.OrderNumber,
                    CustomerName = r.Order.Customer != null ? r.Order.Customer.FullName : "",
                    Reason = r.Reason,
                    ReasonAr = ReturnStatusHelper.GetArabicReason(r.Reason),
                    Status = r.Status,
                    StatusAr = ReturnStatusHelper.GetArabicStatus(r.Status),
                    ItemsCount = r.Items.Count,
                    TotalAmount = r.TotalRefund,
                    CreatedAt = r.CreatedAt,
                    NeedsVendorAction = r.Status == ReturnStatus.Pending,
                    NeedsAdminAction = r.Status == ReturnStatus.VendorApproved
                })
                .ToListAsync();

            return ApiResponse<List<ReturnRequestListDto>>.SuccessResponse(returns);
        }

        public async Task<ApiResponse<ReturnRequestDetailsDto>> GetReturnDetails(int returnId, string? userId = null)
        {
            var query = _context.TbReturnRequests
                .Include(r => r.Order)
                    .ThenInclude(o => o.Customer)
                .Include(r => r.Customer)
                .Include(r => r.Vendor)
                .Include(r => r.Admin)
                .Include(r => r.DeliveryAgent)
                .Include(r => r.InspectedBy)
                .Include(r => r.Items)
                    .ThenInclude(i => i.Vendor)
                .AsQueryable();

            if (!string.IsNullOrEmpty(userId))
            {
                // التحقق من الصلاحيات
                var isAdmin = await _context.UserRoles
                    .AnyAsync(ur => ur.UserId == userId &&
                             _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "Admin"));

                if (!isAdmin)
                {
                    query = query.Where(r => r.CustomerId == userId ||
                                            r.VendorId == userId ||
                                            r.DeliveryAgentId == userId);
                }
            }

            var returnRequest = await query.FirstOrDefaultAsync(r => r.Id == returnId);

            if (returnRequest == null)
                return ApiResponse<ReturnRequestDetailsDto>.FailureResponse("طلب الإرجاع غير موجود");

            var dto = MapToReturnDetails(returnRequest);
            return ApiResponse<ReturnRequestDetailsDto>.SuccessResponse(dto);
        }

        public async Task<ApiResponse> CancelReturnRequest(int returnId, string customerId)
        {
            var returnRequest = await _context.TbReturnRequests
                .Include(r => r.Order)
                .FirstOrDefaultAsync(r => r.Id == returnId && r.CustomerId == customerId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.Pending)
                return ApiResponse.FailureResponse("لا يمكن إلغاء طلب الإرجاع بعد بدء معالجته");

            returnRequest.Status = ReturnStatus.Cancelled;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            // إرجاع حالة الطلب الأصلي
            returnRequest.Order.Status = OrderStatus.Delivered;
            returnRequest.Order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم إلغاء طلب الإرجاع");
        }

        public async Task<ApiResponse> SelectRefundMethod(int returnId, string customerId, RefundMethod method)
        {
            var returnRequest = await _context.TbReturnRequests
                .FirstOrDefaultAsync(r => r.Id == returnId && r.CustomerId == customerId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.InspectionPassed &&
                returnRequest.Status != ReturnStatus.AdminApproved)
                return ApiResponse.FailureResponse("لا يمكن اختيار طريقة الاسترداد في هذه المرحلة");

            returnRequest.RefundMethod = method;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم اختيار طريقة الاسترداد");
        }

        public async Task<ApiResponse<bool>> CanOrderBeReturned(int orderId, string customerId)
        {
            var order = await _context.TbOrders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId);

            if (order == null)
                return ApiResponse<bool>.FailureResponse("الطلب غير موجود");

            if (order.Status != OrderStatus.Delivered)
                return ApiResponse<bool>.SuccessResponse(false, "لا يمكن إرجاع طلب لم يتم تسليمه");

            var returnWindow = 14;
            if (order.DeliveredAt.HasValue && order.DeliveredAt.Value.AddDays(returnWindow) < DateTime.UtcNow)
                return ApiResponse<bool>.SuccessResponse(false, "انتهت فترة الإرجاع");

            return ApiResponse<bool>.SuccessResponse(true, "يمكن إرجاع الطلب");
        }

        #endregion

        #region Vendor

        public async Task<ApiResponse<List<VendorReturnDto>>> GetVendorReturns(string vendorId, ReturnStatus? status = null)
        {
            var query = _context.TbReturnRequests
                .Include(r => r.Order)
                    .ThenInclude(o => o.Customer)
                .Include(r => r.Items)
                    .ThenInclude(i => i.Vendor)
                .Where(r => r.Items.Any(i => i.VendorId == vendorId));

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            var returns = await query
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new VendorReturnDto
                {
                    Id = r.Id,
                    ReturnBarcode = r.ReturnBarcode,
                    OrderNumber = r.Order.OrderNumber,
                    CustomerName = r.Order.Customer != null ? r.Order.Customer.FullName : "",
                    Reason = r.Reason,
                    ReasonAr = ReturnStatusHelper.GetArabicReason(r.Reason),
                    ReasonDetails = r.ReasonDetails,
                    Images = r.Images,
                    Status = r.Status,
                    StatusAr = ReturnStatusHelper.GetArabicStatus(r.Status),
                    TotalAmount = r.Items.Where(i => i.VendorId == vendorId).Sum(i => i.Total),
                    CreatedAt = r.CreatedAt,
                    CanRespond = r.Status == ReturnStatus.Pending,
                    Items = r.Items.Where(i => i.VendorId == vendorId).Select(i => new ReturnItemDetailsDto
                    {
                        Id = i.Id,
                        OrderItemId = i.OrderItemId,
                        ProductId = i.ProductId,
                        ProductNameAr = i.ProductNameAr,
                        ProductNameEn = i.ProductNameEn,
                        ProductImage = i.ProductImage,
                        VariantInfo = i.VariantInfo,
                        Quantity = i.Quantity,
                        OriginalQuantity = i.OriginalQuantity,
                        UnitPrice = i.UnitPrice,
                        Total = i.Total,
                        VendorId = i.VendorId,
                        VendorName = i.Vendor != null ? i.Vendor.FullName : ""
                    }).ToList()
                })
                .ToListAsync();

            return ApiResponse<List<VendorReturnDto>>.SuccessResponse(returns);
        }

        public async Task<ApiResponse> VendorRespondToReturn(string vendorId, VendorReturnResponseDto dto)
        {
            var returnRequest = await _context.TbReturnRequests
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == dto.ReturnRequestId &&
                                         r.Items.Any(i => i.VendorId == vendorId));

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.Pending)
                return ApiResponse.FailureResponse("لا يمكن الرد على هذا الطلب");

            returnRequest.VendorApproval = dto.Approved;
            returnRequest.VendorNotes = dto.Notes;
            returnRequest.VendorResponseAt = DateTime.UtcNow;
            returnRequest.Status = dto.Approved ? ReturnStatus.VendorApproved : ReturnStatus.VendorRejected;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var message = dto.Approved ? "تم قبول طلب الإرجاع" : "تم رفض طلب الإرجاع";
            return ApiResponse.SuccessResponse(message);
        }

        public async Task<ApiResponse<ReturnStatisticsDto>> GetVendorReturnStatistics(string vendorId)
        {
            var returns = await _context.TbReturnRequests
                .Include(r => r.Items)
                .Where(r => r.Items.Any(i => i.VendorId == vendorId))
                .ToListAsync();

            var stats = new ReturnStatisticsDto
            {
                TotalReturns = returns.Count,
                PendingReturns = returns.Count(r => r.Status == ReturnStatus.Pending ||
                                                    r.Status == ReturnStatus.VendorApproved),
                ApprovedReturns = returns.Count(r => r.Status == ReturnStatus.AdminApproved ||
                                                     r.Status == ReturnStatus.RefundCompleted),
                RejectedReturns = returns.Count(r => r.Status == ReturnStatus.VendorRejected ||
                                                     r.Status == ReturnStatus.AdminRejected),
                CompletedReturns = returns.Count(r => r.Status == ReturnStatus.RefundCompleted),
                TotalRefundedAmount = returns
                    .Where(r => r.Status == ReturnStatus.RefundCompleted)
                    .SelectMany(r => r.Items.Where(i => i.VendorId == vendorId))
                    .Sum(i => i.Total),
                ReasonBreakdown = returns
                    .GroupBy(r => r.Reason)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            // حساب متوسط وقت المعالجة
            var completedReturns = returns.Where(r => r.RefundedAt.HasValue).ToList();
            if (completedReturns.Any())
            {
                stats.AverageProcessingDays = (decimal)completedReturns
                    .Average(r => (r.RefundedAt!.Value - r.CreatedAt).TotalDays);
            }

            return ApiResponse<ReturnStatisticsDto>.SuccessResponse(stats);
        }

        #endregion

        #region Admin

        public async Task<PagedResponse<List<ReturnRequestListDto>>> GetAllReturns(ReturnFilterDto filter)
        {
            var query = _context.TbReturnRequests
                .Include(r => r.Order)
                    .ThenInclude(o => o.Customer)
                .Include(r => r.Customer)
                .Include(r => r.Items)
                .AsQueryable();

            // Apply filters
            if (filter.Status.HasValue)
                query = query.Where(r => r.Status == filter.Status.Value);

            if (!string.IsNullOrEmpty(filter.CustomerId))
                query = query.Where(r => r.CustomerId == filter.CustomerId);

            if (!string.IsNullOrEmpty(filter.VendorId))
                query = query.Where(r => r.Items.Any(i => i.VendorId == filter.VendorId));

            if (filter.Reason.HasValue)
                query = query.Where(r => r.Reason == filter.Reason.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(r => r.CreatedAt >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(r => r.CreatedAt <= filter.ToDate.Value);

            var totalCount = await query.CountAsync();

            var returns = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => new ReturnRequestListDto
                {
                    Id = r.Id,
                    ReturnBarcode = r.ReturnBarcode,
                    OrderNumber = r.Order.OrderNumber,
                    CustomerName = r.Customer != null ? r.Customer.FullName : "",
                    Reason = r.Reason,
                    ReasonAr = ReturnStatusHelper.GetArabicReason(r.Reason),
                    Status = r.Status,
                    StatusAr = ReturnStatusHelper.GetArabicStatus(r.Status),
                    ItemsCount = r.Items.Count,
                    TotalAmount = r.TotalRefund,
                    CreatedAt = r.CreatedAt,
                    NeedsVendorAction = r.Status == ReturnStatus.Pending,
                    NeedsAdminAction = r.Status == ReturnStatus.VendorApproved
                })
                .ToListAsync();

            return PagedResponse<List<ReturnRequestListDto>>.SuccessResponse(
                returns, filter.Page, filter.PageSize, totalCount);
        }

        public async Task<ApiResponse> AdminRespondToReturn(string adminId, AdminReturnResponseDto dto)
        {
            var returnRequest = await _context.TbReturnRequests
                .Include(r => r.Order)
                .FirstOrDefaultAsync(r => r.Id == dto.ReturnRequestId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.VendorApproved)
                return ApiResponse.FailureResponse("يجب أن يوافق التاجر أولاً");

            returnRequest.AdminApproval = dto.Approved;
            returnRequest.AdminNotes = dto.Notes;
            returnRequest.AdminId = adminId;
            returnRequest.AdminResponseAt = DateTime.UtcNow;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            if (dto.Approved)
            {
                returnRequest.Status = ReturnStatus.AdminApproved;

                // تحديد طريقة الاستلام
                if (dto.PickupType.HasValue)
                {
                    returnRequest.PickupType = dto.PickupType.Value;

                    if (dto.PickupType == ReturnPickupType.AgentPickup && dto.ScheduledPickupDate.HasValue)
                    {
                        returnRequest.ScheduledPickupDate = dto.ScheduledPickupDate.Value;
                        returnRequest.Status = ReturnStatus.PickupScheduled;
                    }
                }
            }
            else
            {
                returnRequest.Status = ReturnStatus.AdminRejected;

                // إرجاع حالة الطلب الأصلي
                returnRequest.Order.Status = OrderStatus.Delivered;
                returnRequest.Order.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            var message = dto.Approved ? "تم قبول طلب الإرجاع" : "تم رفض طلب الإرجاع";
            return ApiResponse.SuccessResponse(message);
        }

        public async Task<ApiResponse> AssignReturnAgent(AssignReturnAgentDto dto)
        {
            var returnRequest = await _context.TbReturnRequests
                .FirstOrDefaultAsync(r => r.Id == dto.ReturnRequestId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.AdminApproved &&
                returnRequest.Status != ReturnStatus.PickupScheduled)
                return ApiResponse.FailureResponse("لا يمكن تعيين مندوب في هذه المرحلة");

            var agent = await _context.Users.FindAsync(dto.DeliveryAgentId);
            if (agent == null)
                return ApiResponse.FailureResponse("المندوب غير موجود");

            returnRequest.DeliveryAgentId = dto.DeliveryAgentId;
            returnRequest.ScheduledPickupDate = dto.ScheduledPickupDate;
            returnRequest.PickupType = ReturnPickupType.AgentPickup;
            returnRequest.Status = ReturnStatus.PickupScheduled;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تعيين المندوب بنجاح");
        }

        public async Task<ApiResponse> MarkReturnReceivedInWarehouse(int returnId, string employeeId)
        {
            var returnRequest = await _context.TbReturnRequests
                .FirstOrDefaultAsync(r => r.Id == returnId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.PickedUp &&
                returnRequest.Status != ReturnStatus.AdminApproved) // للعملاء اللي يجوا بنفسهم
                return ApiResponse.FailureResponse("لا يمكن تسجيل الاستلام في هذه المرحلة");

            returnRequest.Status = ReturnStatus.InWarehouse;
            returnRequest.ReceivedInWarehouseAt = DateTime.UtcNow;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تسجيل وصول المرتجع للمخزن");
        }

        public async Task<ApiResponse> RecordInspectionResult(string inspectorId, ReturnInspectionDto dto)
        {
            var returnRequest = await _context.TbReturnRequests
                .Include(r => r.Items)
                    .ThenInclude(i => i.OrderItem)
                        .ThenInclude(oi => oi!.Product)
                .FirstOrDefaultAsync(r => r.Id == dto.ReturnRequestId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.InWarehouse)
                return ApiResponse.FailureResponse("المرتجع لم يصل للمخزن بعد");

            returnRequest.InspectionPassed = dto.Passed;
            returnRequest.InspectionNotes = dto.Notes;
            returnRequest.InspectedById = inspectorId;
            returnRequest.InspectedAt = DateTime.UtcNow;
            returnRequest.Status = dto.Passed ? ReturnStatus.InspectionPassed : ReturnStatus.InspectionFailed;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            // تحديث فحص كل منتج
            if (dto.ItemsInspection != null)
            {
                foreach (var itemInspection in dto.ItemsInspection)
                {
                    var item = returnRequest.Items.FirstOrDefault(i => i.Id == itemInspection.ReturnItemId);
                    if (item != null)
                    {
                        item.ItemInspectionPassed = itemInspection.Passed;
                        item.ItemInspectionNotes = itemInspection.Notes;

                        // إرجاع للمخزون
                        if (itemInspection.ReturnToStock && itemInspection.Passed)
                        {
                            item.ReturnedToStock = true;
                            item.ReturnedToStockAt = DateTime.UtcNow;

                            // تحديث مخزون المنتج
                            var product = item.OrderItem?.Product;
                            if (product != null)
                            {
                                product.Stock += item.Quantity;
                            }
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();

            var message = dto.Passed ? "تم الفحص - المنتج مقبول" : "تم الفحص - المنتج مرفوض";
            return ApiResponse.SuccessResponse(message);
        }

        public async Task<ApiResponse> ProcessRefund(string adminId, ProcessRefundDto dto)
        {
            var returnRequest = await _context.TbReturnRequests
                .Include(r => r.Customer)
                .Include(r => r.Items)
                .Include(r => r.Order)
                .FirstOrDefaultAsync(r => r.Id == dto.ReturnRequestId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود");

            if (returnRequest.Status != ReturnStatus.InspectionPassed &&
                returnRequest.Status != ReturnStatus.AdminApproved)
                return ApiResponse.FailureResponse("لا يمكن معالجة الاسترداد في هذه المرحلة");

            // تحديد المبلغ
            var refundAmount = dto.CustomRefundAmount ?? returnRequest.TotalRefund;
            returnRequest.TotalRefund = refundAmount;
            returnRequest.RefundMethod = dto.Method;
            returnRequest.Status = ReturnStatus.RefundProcessing;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            if (dto.Method == RefundMethod.Wallet)
            {
                // إضافة للمحفظة
                var wallet = await _context.TbCustomerWallets
                    .FirstOrDefaultAsync(w => w.CustomerId == returnRequest.CustomerId);

                if (wallet == null)
                {
                    wallet = new CustomerWallet
                    {
                        CustomerId = returnRequest.CustomerId,
                        Balance = 0,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.TbCustomerWallets.Add(wallet);
                    await _context.SaveChangesAsync();
                }

                var balanceBefore = wallet.Balance;
                wallet.Balance += refundAmount;
                wallet.UpdatedAt = DateTime.UtcNow;

                // تسجيل العملية
                var transaction = new WalletTransaction
                {
                    WalletId = wallet.Id,
                    Type = WalletTransactionType.Credit,
                    Amount = refundAmount,
                    BalanceBefore = balanceBefore,
                    BalanceAfter = wallet.Balance,
                    Description = $"استرداد طلب مرتجع #{returnRequest.ReturnBarcode}",
                    ReferenceType = "Return",
                    ReferenceId = returnRequest.Id,
                    CreatedAt = DateTime.UtcNow
                };
                _context.TbWalletTransactions.Add(transaction);

                returnRequest.Status = ReturnStatus.RefundCompleted;
                returnRequest.RefundedAt = DateTime.UtcNow;
            }
            else
            {
                // استرداد مباشر - يتم يدوياً
                // يمكن إضافة تكامل مع بوابة دفع هنا
                returnRequest.Status = ReturnStatus.RefundCompleted;
                returnRequest.RefundedAt = DateTime.UtcNow;
            }

            // خصم من رصيد التاجر (الشحن)
            foreach (var item in returnRequest.Items)
            {
                // حساب نسبة التاجر من الشحن
                if (returnRequest.RefundAmount > 0)
                {
                    var vendorShare = (item.Total / returnRequest.RefundAmount) * returnRequest.ShippingDeduction;
                    // يمكن إضافة خصم من رصيد التاجر هنا
                    // await DeductFromVendorBalance(item.VendorId, vendorShare);
                }
            }

            // تحديث حالة الـ Order
            returnRequest.Order.PaymentStatus = PaymentStatus.Refunded;
            returnRequest.Order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم معالجة الاسترداد بنجاح");
        }

        public async Task<ApiResponse<ReturnStatisticsDto>> GetReturnStatistics(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.TbReturnRequests.AsQueryable();

            if (fromDate.HasValue)
                query = query.Where(r => r.CreatedAt >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(r => r.CreatedAt <= toDate.Value);

            var returns = await query.ToListAsync();

            var stats = new ReturnStatisticsDto
            {
                TotalReturns = returns.Count,
                PendingReturns = returns.Count(r =>
                    r.Status == ReturnStatus.Pending ||
                    r.Status == ReturnStatus.VendorApproved ||
                    r.Status == ReturnStatus.AdminApproved ||
                    r.Status == ReturnStatus.PickupScheduled ||
                    r.Status == ReturnStatus.PickedUp ||
                    r.Status == ReturnStatus.InWarehouse),
                ApprovedReturns = returns.Count(r =>
                    r.Status == ReturnStatus.InspectionPassed ||
                    r.Status == ReturnStatus.RefundProcessing ||
                    r.Status == ReturnStatus.RefundCompleted),
                RejectedReturns = returns.Count(r =>
                    r.Status == ReturnStatus.VendorRejected ||
                    r.Status == ReturnStatus.AdminRejected ||
                    r.Status == ReturnStatus.InspectionFailed),
                CompletedReturns = returns.Count(r => r.Status == ReturnStatus.RefundCompleted),
                TotalRefundedAmount = returns
                    .Where(r => r.Status == ReturnStatus.RefundCompleted)
                    .Sum(r => r.TotalRefund),
                ReasonBreakdown = returns
                    .GroupBy(r => r.Reason)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            // حساب متوسط وقت المعالجة
            var completedReturns = returns.Where(r => r.RefundedAt.HasValue).ToList();
            if (completedReturns.Any())
            {
                stats.AverageProcessingDays = (decimal)completedReturns
                    .Average(r => (r.RefundedAt!.Value - r.CreatedAt).TotalDays);
            }

            return ApiResponse<ReturnStatisticsDto>.SuccessResponse(stats);
        }

        #endregion

        #region Delivery Agent

        public async Task<ApiResponse<List<ReturnPickupTaskDto>>> GetAgentReturnTasks(string agentId)
        {
            var tasks = await _context.TbReturnRequests
                .Include(r => r.Customer)
                .Include(r => r.Order)
                .Include(r => r.Items)
                .Where(r => r.DeliveryAgentId == agentId &&
                           (r.Status == ReturnStatus.PickupScheduled ||
                            r.Status == ReturnStatus.PickedUp))
                .OrderBy(r => r.ScheduledPickupDate)
                .Select(r => new ReturnPickupTaskDto
                {
                    ReturnRequestId = r.Id,
                    ReturnBarcode = r.ReturnBarcode,
                    CustomerName = r.Customer != null ? r.Customer.FullName : "",
                    CustomerPhone = r.Customer != null ? r.Customer.PhoneNumber ?? "" : "",
                    CustomerAddress = r.Order.ShippingAddress,
                    ScheduledPickupDate = r.ScheduledPickupDate ?? DateTime.UtcNow,
                    ItemsCount = r.Items.Count,
                    Status = r.Status,
                    StatusAr = ReturnStatusHelper.GetArabicStatus(r.Status)
                })
                .ToListAsync();

            return ApiResponse<List<ReturnPickupTaskDto>>.SuccessResponse(tasks);
        }

        public async Task<ApiResponse> ConfirmReturnPickup(int returnId, string agentId)
        {
            var returnRequest = await _context.TbReturnRequests
                .FirstOrDefaultAsync(r => r.Id == returnId && r.DeliveryAgentId == agentId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود أو غير مخصص لك");

            if (returnRequest.Status != ReturnStatus.PickupScheduled)
                return ApiResponse.FailureResponse("لا يمكن تأكيد الاستلام في هذه المرحلة");

            returnRequest.Status = ReturnStatus.PickedUp;
            returnRequest.PickedUpAt = DateTime.UtcNow;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تأكيد استلام المرتجع من العميل");
        }

        public async Task<ApiResponse> DeliverReturnToWarehouse(int returnId, string agentId)
        {
            var returnRequest = await _context.TbReturnRequests
                .FirstOrDefaultAsync(r => r.Id == returnId && r.DeliveryAgentId == agentId);

            if (returnRequest == null)
                return ApiResponse.FailureResponse("طلب الإرجاع غير موجود أو غير مخصص لك");

            if (returnRequest.Status != ReturnStatus.PickedUp)
                return ApiResponse.FailureResponse("يجب استلام المرتجع من العميل أولاً");

            returnRequest.Status = ReturnStatus.InWarehouse;
            returnRequest.ReceivedInWarehouseAt = DateTime.UtcNow;
            returnRequest.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تسليم المرتجع للمخزن");
        }

        #endregion

        #region Private Helpers

        private static ReturnRequestDetailsDto MapToReturnDetails(ReturnRequest r)
        {
            return new ReturnRequestDetailsDto
            {
                Id = r.Id,
                ReturnBarcode = r.ReturnBarcode,
                OrderId = r.OrderId,
                OrderNumber = r.Order?.OrderNumber ?? "",
                CustomerId = r.CustomerId,
                CustomerName = r.Customer?.FullName ?? r.Order?.Customer?.FullName ?? "",
                CustomerPhone = r.Customer?.PhoneNumber ?? r.Order?.Customer?.PhoneNumber ?? "",
                CustomerAddress = r.Order?.ShippingAddress ?? "",
                Reason = r.Reason,
                ReasonAr = ReturnStatusHelper.GetArabicReason(r.Reason),
                ReasonDetails = r.ReasonDetails,
                Images = r.Images,
                Status = r.Status,
                StatusAr = ReturnStatusHelper.GetArabicStatus(r.Status),
                VendorApproval = r.VendorApproval,
                VendorNotes = r.VendorNotes,
                VendorResponseAt = r.VendorResponseAt,
                AdminApproval = r.AdminApproval,
                AdminNotes = r.AdminNotes,
                AdminName = r.Admin?.FullName,
                AdminResponseAt = r.AdminResponseAt,
                PickupType = r.PickupType,
                DeliveryAgentName = r.DeliveryAgent?.FullName,
                DeliveryAgentPhone = r.DeliveryAgent?.PhoneNumber,
                ScheduledPickupDate = r.ScheduledPickupDate,
                PickedUpAt = r.PickedUpAt,
                ReceivedInWarehouseAt = r.ReceivedInWarehouseAt,
                InspectionPassed = r.InspectionPassed,
                InspectionNotes = r.InspectionNotes,
                InspectedAt = r.InspectedAt,
                RefundMethod = r.RefundMethod,
                RefundAmount = r.RefundAmount,
                ShippingDeduction = r.ShippingDeduction,
                TotalRefund = r.TotalRefund,
                RefundedAt = r.RefundedAt,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                Items = r.Items.Select(i => new ReturnItemDetailsDto
                {
                    Id = i.Id,
                    OrderItemId = i.OrderItemId,
                    ProductId = i.ProductId,
                    ProductNameAr = i.ProductNameAr,
                    ProductNameEn = i.ProductNameEn,
                    ProductImage = i.ProductImage,
                    VariantInfo = i.VariantInfo,
                    Quantity = i.Quantity,
                    OriginalQuantity = i.OriginalQuantity,
                    UnitPrice = i.UnitPrice,
                    Total = i.Total,
                    VendorId = i.VendorId,
                    VendorName = i.Vendor?.FullName ?? "",
                    ItemInspectionPassed = i.ItemInspectionPassed,
                    ItemInspectionNotes = i.ItemInspectionNotes,
                    ReturnedToStock = i.ReturnedToStock
                }).ToList()
            };
        }

        public async Task<string> GenerateReturnBarcode()
        {
            var prefix = "RET";
            var date = DateTime.UtcNow.ToString("yyMMdd");
            var lastReturn = await _context.TbReturnRequests
                .Where(r => r.ReturnBarcode.StartsWith($"{prefix}-{date}"))
                .OrderByDescending(r => r.Id)
                .FirstOrDefaultAsync();

            int sequence = 1;
            if (lastReturn != null)
            {
                var lastSequence = lastReturn.ReturnBarcode.Split('-').LastOrDefault();
                if (!string.IsNullOrEmpty(lastSequence) && int.TryParse(lastSequence, out int parsed))
                    sequence = parsed + 1;
            }

            return $"{prefix}-{date}-{sequence:D4}";
        }

        #endregion
    }
}