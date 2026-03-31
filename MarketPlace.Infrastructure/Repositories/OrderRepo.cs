using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class OrderRepo : IOrder
    {
        private readonly MarketPlaceDbContext _context;
        private readonly IBarcodeService _barcodeService;

        public OrderRepo(MarketPlaceDbContext context, IBarcodeService barcodeService)
        {
            _context = context;
            _barcodeService = barcodeService;
        }

        // ═══════════════════════════════════════════════════════════════════════════
        // FILE: OrderRepo.cs - CreateOrder (FIXED)
        // ═══════════════════════════════════════════════════════════════════════════

        public async Task<ApiResponse<OrderResponseDto>> CreateOrder(string userId, CreateOrderDto dto)
        {
            // Get cart items with vendor info
            var cartItems = await _context.TbCartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p.Vendor)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
                return ApiResponse<OrderResponseDto>.FailureResponse("السلة فارغة");

            // Validate stock
            foreach (var item in cartItems)
            {
                if (item.Product.Stock < item.Quantity)
                    return ApiResponse<OrderResponseDto>.FailureResponse($"المنتج {item.Product.NameAr} غير متوفر بالكمية المطلوبة");
            }

            // Calculate totals (with commission markup)
            static decimal GetDisplayPrice(CartItem c) =>
                Math.Round(c.Product.Price * (1 + (c.Product.Vendor?.CommissionRate ?? 0) / 100m), 2);

            var subTotal = cartItems.Sum(c => GetDisplayPrice(c) * c.Quantity);

            // Get shipping cost from governorate
            decimal shippingCost = 25m;

            if (dto.DeliveryType == DeliveryType.ToWarehouse)
            {
                shippingCost = 0;
            }
            else if (dto.GovernorateId.HasValue)
            {
                var governorate = await _context.TbGovernorates
                    .FirstOrDefaultAsync(g => g.Id == dto.GovernorateId.Value);

                if (governorate != null)
                {
                    shippingCost = governorate.IsFreeShipping ? 0 : governorate.ShippingCost;
                }
            }

            // Apply promo code
            decimal promoDiscount = 0;
            int? promoCodeId = null;

            if (!string.IsNullOrEmpty(dto.PromoCode))
            {
                var promoCode = await _context.TbPromoCodes
                    .FirstOrDefaultAsync(p => p.Code.ToUpper() == dto.PromoCode.ToUpper() && p.IsActive);

                if (promoCode != null)
                {
                    var now = DateTime.UtcNow;
                    bool isValid = true;

                    if (promoCode.StartDate.HasValue && now < promoCode.StartDate.Value)
                        isValid = false;

                    if (promoCode.EndDate.HasValue && now > promoCode.EndDate.Value)
                        isValid = false;

                    if (promoCode.MinOrderAmount.HasValue && subTotal < promoCode.MinOrderAmount.Value)
                        isValid = false;

                    if (promoCode.MaxUsageCount.HasValue && promoCode.UsedCount >= promoCode.MaxUsageCount.Value)
                        isValid = false;

                    if (promoCode.MaxUsagePerUser.HasValue)
                    {
                        var userUsageCount = await _context.TbPromoCodeUsages
                            .CountAsync(u => u.PromoCodeId == promoCode.Id && u.UserId == userId);

                        if (userUsageCount >= promoCode.MaxUsagePerUser.Value)
                            isValid = false;
                    }

                    if (isValid)
                    {
                        if (promoCode.Type == DiscountType.Percentage)
                        {
                            promoDiscount = subTotal * promoCode.Value / 100;
                            if (promoCode.MaxDiscount.HasValue && promoDiscount > promoCode.MaxDiscount.Value)
                                promoDiscount = promoCode.MaxDiscount.Value;
                        }
                        else
                        {
                            promoDiscount = promoCode.Value;
                            if (promoDiscount > subTotal)
                                promoDiscount = subTotal;
                        }

                        promoCodeId = promoCode.Id;
                        promoCode.UsedCount++;
                    }
                }
            }

            var total = subTotal + shippingCost - promoDiscount;

            // Get user and CustomerQRCode
            var user = await _context.Users.FindAsync(userId);
            var customerQRCode = user?.CustomerQRCode ?? $"CUSTOMER-{userId}";

            // Generate order number ONCE
            var orderNumber = GenerateOrderNumber();

            // ✅ STEP 1: Create Order
            var order = new Order
            {
                OrderNumber = orderNumber,
                CustomerId = userId,
                CustomerQRCode = customerQRCode,
                ShippingName = dto.ShippingName,
                ShippingPhone = dto.ShippingPhone,
                ShippingAddress = dto.ShippingAddress,
                ShippingCity = dto.ShippingCity,
                ShippingNotes = dto.ShippingNotes,
                GovernorateId = dto.GovernorateId,
                SubTotal = subTotal,
                ShippingCost = shippingCost,
                Discount = promoDiscount,
                PromoCodeId = promoCodeId,
                Total = total,
                PaymentMethod = dto.PaymentMethod ?? "COD",
                Status = OrderStatus.Pending,
                PaymentStatus = PaymentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbOrders.AddAsync(order);
            await _context.SaveChangesAsync(); // ✅ Save order FIRST to get ID

            // ✅ STEP 2: NOW create WarehouseOrder (order.Id exists now)
            var warehouseOrder = new WarehouseOrder
            {
                OrderId = order.Id, // ✅ NOW we have a valid order.Id
                Status = WarehouseOrderStatus.Created,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbWarehouseOrders.AddAsync(warehouseOrder);
            await _context.SaveChangesAsync(); // ✅ Save WarehouseOrder

            // ✅ STEP 3: Generate QR code
            try
            {
                var qrCodePath = _barcodeService.GenerateOrderQRCode(orderNumber);
                order.QRCodePath = qrCodePath;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"QR Code generation failed: {ex.Message}");
            }

            // ✅ STEP 4: Record promo code usage
            if (promoCodeId.HasValue && promoDiscount > 0)
            {
                var usage = new PromoCodeUsage
                {
                    PromoCodeId = promoCodeId.Value,
                    UserId = userId,
                    OrderId = order.Id,
                    DiscountAmount = promoDiscount,
                    UsedAt = DateTime.UtcNow
                };
                await _context.TbPromoCodeUsages.AddAsync(usage);
                await _context.SaveChangesAsync();
            }

            // ✅ STEP 5: Create order items & update stock
            var orderItems = new List<OrderItem>();
            foreach (var cartItem in cartItems)
            {
                var displayPrice = GetDisplayPrice(cartItem);
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    VendorId = cartItem.Product.VendorId,
                    ProductNameAr = cartItem.Product.NameAr,
                    ProductNameEn = cartItem.Product.NameEn,
                    ProductImage = cartItem.Product.MainImage,
                    Quantity = cartItem.Quantity,
                    UnitPrice = displayPrice,
                    Total = displayPrice * cartItem.Quantity,
                    SelectedSize = cartItem.SelectedSize,
                    SelectedColor = cartItem.SelectedColor
                };

                orderItems.Add(orderItem);
                await _context.TbOrderItems.AddAsync(orderItem);

                cartItem.Product.Stock -= cartItem.Quantity;
                cartItem.Product.SalesCount += cartItem.Quantity;
            }

            await _context.SaveChangesAsync();

            // ✅ STEP 6: Create Shipment
            var shipment = new Shipment
            {
                ShipmentBarcode = GenerateShipmentBarcode(),
                OrderId = order.Id,
                CustomerId = userId,
                CustomerName = dto.ShippingName,
                CustomerPhone = dto.ShippingPhone,
                ShippingAddress = dto.ShippingAddress,
                ShippingCity = dto.ShippingCity,
                Status = ShipmentStatus.Pending,
                DeliveryType = dto.DeliveryType,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TbShipments.AddAsync(shipment);
            await _context.SaveChangesAsync();

            // ✅ STEP 7: Create VendorOrders
            var itemsByVendor = orderItems.GroupBy(i => i.VendorId);
            var itemIndex = 1;

            foreach (var vendorGroup in itemsByVendor)
            {
                var vendor = cartItems.FirstOrDefault(c => c.Product.VendorId == vendorGroup.Key)?.Product.Vendor;

                var vendorOrder = new VendorOrder
                {
                    VendorOrderBarcode = GenerateVendorOrderBarcode(shipment.Id),
                    ShipmentId = shipment.Id,
                    VendorId = vendorGroup.Key,
                    VendorName = vendor?.FullName ?? "",
                    VendorPhone = vendor?.PhoneNumber,
                    VendorAddress = vendor?.Address,
                    Status = VendorOrderStatus.Pending,
                    DeliveryType = dto.DeliveryType,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.TbVendorOrders.AddAsync(vendorOrder);
                await _context.SaveChangesAsync();

                // Create VendorOrderItems
                foreach (var orderItem in vendorGroup)
                {
                    var vendorOrderItem = new VendorOrderItem
                    {
                        ItemBarcode = GenerateItemBarcode(shipment.Id, itemIndex++),
                        VendorOrderId = vendorOrder.Id,
                        OrderItemId = orderItem.Id,
                        ProductId = orderItem.ProductId,
                        ProductNameAr = orderItem.ProductNameAr,
                        ProductNameEn = orderItem.ProductNameEn,
                        ProductImage = orderItem.ProductImage,
                        Quantity = orderItem.Quantity,
                        UnitPrice = orderItem.UnitPrice,
                        Total = orderItem.Total
                    };

                    await _context.TbVendorOrderItems.AddAsync(vendorOrderItem);
                }
            }

            await _context.SaveChangesAsync();

            // ✅ STEP 8: Clear cart
            _context.TbCartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return await GetOrderById(order.Id, userId, true);
        }

        // MarketPlace.Infrastructure/Repositories/OrderRepo.cs

        //public async Task<ApiResponse<OrderDetailsDto>> CreateOrder(CreateOrderDto dto, string userId, string customerQRCode)
        //{
        //    using var transaction = await _context.Database.BeginTransactionAsync();

        //    try
        //    {
        //        // Group items by vendor
        //        var itemsByVendor = dto.Items
        //            .GroupBy(i => i.VendorId)
        //            .ToList();

        //        var createdOrders = new List<Order>();

        //        foreach (var vendorGroup in itemsByVendor)
        //        {
        //            var vendorId = vendorGroup.Key;
        //            var vendorItems = vendorGroup.ToList();

        //            // Calculate vendor totals
        //            var vendorSubTotal = vendorItems.Sum(i => i.UnitPrice * i.Quantity);

        //            // Shipping distribution
        //            decimal vendorShippingShare = 0;
        //            if (dto.SubTotal > 0)
        //            {
        //                var vendorPercentage = vendorSubTotal / dto.SubTotal;
        //                vendorShippingShare = dto.ShippingCost * vendorPercentage;
        //            }

        //            var vendorTotal = vendorSubTotal + vendorShippingShare;

        //            // ✅ Create Order with CustomerQRCode
        //            var order = new Order
        //            {
        //                OrderNumber = GenerateOrderNumber(),
        //                CustomerId = userId,
        //                CustomerQRCode = customerQRCode, // ✅ Set Customer QR

        //                // Vendor-specific amounts
        //                SubTotal = vendorSubTotal,
        //                ShippingCost = vendorShippingShare,
        //                Total = vendorTotal,

        //                // Shipping info
        //                ShippingName = dto.ShippingName,
        //                ShippingPhone = dto.ShippingPhone,
        //                ShippingAddress = dto.ShippingAddress,
        //                ShippingCity = dto.ShippingCity,
        //                ShippingNotes = dto.ShippingNotes,

        //                PaymentMethod = dto.PaymentMethod,
        //                PaymentStatus = PaymentStatus.Pending,
        //                Status = OrderStatus.Pending,

        //                CreatedAt = DateTime.UtcNow,
        //                UpdatedAt = DateTime.UtcNow
        //            };

        //            _context.TbOrders.Add(order);
        //            await _context.SaveChangesAsync(); // Get OrderId

        //            // Add Order Items
        //            foreach (var item in vendorItems)
        //            {
        //                var product = await _context.TbProducts.FindAsync(item.ProductId);
        //                if (product == null) continue;

        //                var orderItem = new OrderItem
        //                {
        //                    OrderId = order.Id,
        //                    ProductId = item.ProductId,
        //                    Quantity = item.Quantity,
        //                    UnitPrice = item.UnitPrice,
        //                    Total = item.UnitPrice * item.Quantity
        //                };

        //                _context.TbOrderItems.Add(orderItem);

        //                // Update stock
        //                product.Stock -= item.Quantity;
        //            }

        //            // ✅ Create WarehouseOrder automatically if delivery type is ToWarehouse
        //            if (dto.DeliveryType == DeliveryType.ToWarehouse)
        //            {
        //                var warehouseOrder = new WarehouseOrder
        //                {
        //                    OrderId = order.Id,
        //                    Status = WarehouseOrderStatus.Created,
        //                    CreatedAt = DateTime.UtcNow
        //                };

        //                _context.TbWarehouseOrders.Add(warehouseOrder);
        //            }

        //            createdOrders.Add(order);
        //        }

        //        await _context.SaveChangesAsync();
        //        await transaction.CommitAsync();

        //        // Return first order details (or you can return all)
        //        var firstOrder = createdOrders.First();
        //        var orderDto = await GetOrderById(firstOrder.Id, userId);

        //        return orderDto;
        //    }
        //    catch (Exception ex)
        //    {
        //        await transaction.RollbackAsync();
        //        return ApiResponse<OrderDetailsDto>.FailureResponse($"فشل إنشاء الطلب: {ex.Message}");
        //    }
        //}

        //private string GenerateOrderNumber()
        //{
        //    return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".Substring(0, 20);
        //}

        public async Task<ApiResponse<List<OrderListDto>>> GetUserOrders(string userId)
        {
            var orders = await _context.TbOrders
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerId == userId)
                .Where(o => o.Status != OrderStatus.Cancelled)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var orderIds = orders.Select(o => o.Id).ToList();
            var shipments = await _context.TbShipments
                .Where(s => orderIds.Contains(s.OrderId))
                .ToDictionaryAsync(s => s.OrderId, s => s);

            var orderList = orders.Select(o =>
            {
                var shipment = shipments.GetValueOrDefault(o.Id);
                var displayStatus = o.Status;

                // ✅ Map ShipmentStatus to OrderStatus for accurate display
                if (shipment != null)
                {
                    displayStatus = shipment.Status switch
                    {
                        ShipmentStatus.Pending => OrderStatus.Pending,
                        ShipmentStatus.Processing => OrderStatus.Processing,
                        ShipmentStatus.PartiallyPicked => OrderStatus.Processing,
                        ShipmentStatus.ReadyForPickup => OrderStatus.Shipped,
                        ShipmentStatus.OutForDelivery => OrderStatus.OutForDelivery, // ✅ CRITICAL
                        ShipmentStatus.Delivered => OrderStatus.Delivered,
                        ShipmentStatus.Cancelled => OrderStatus.Cancelled,
                        _ => o.Status
                    };
                }

                return new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    Status = displayStatus, // ✅ Use mapped status
                    PaymentStatus = o.PaymentStatus,
                    PaymentMethod = o.PaymentMethod,
                    Total = o.Total,
                    ItemsCount = o.OrderItems.Count,
                    CreatedAt = o.CreatedAt,
                    IsVendorSeen = o.IsVendorSeen,
                    HasDeliveryFailure = o.HasDeliveryFailure
                };
            }).ToList();

            return ApiResponse<List<OrderListDto>>.SuccessResponse(orderList);
        }

        public async Task<ApiResponse<OrderResponseDto>> GetOrderById(int id, string userId, bool isAdmin)
        {
            var order = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAgent)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Vendor)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return ApiResponse<OrderResponseDto>.FailureResponse("الطلب غير موجود");

            //if (!isAdmin && order.CustomerId != userId)
            //    return ApiResponse<OrderResponseDto>.FailureResponse("غير مصرح لك بعرض هذا الطلب");

            var response = await MapToResponseWithShipment(order);
            return ApiResponse<OrderResponseDto>.SuccessResponse(response);
        }

        public async Task<ApiResponse> CancelOrder(int id, string userId, CancelOrderDto? dto = null)
        {
            var order = await _context.TbOrders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.CustomerId == userId);

            if (order == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
                return ApiResponse.FailureResponse("لا يمكن إلغاء الطلب في هذه المرحلة");

            foreach (var item in order.OrderItems)
            {
                if (item.Product != null)
                {
                    item.Product.Stock += item.Quantity;
                    item.Product.SalesCount -= item.Quantity;
                }
            }

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم إلغاء الطلب بنجاح");
        }

        public async Task<ApiResponse<List<OrderListDto>>> GetVendorOrders(string vendorId)
        {
            var orderIds = await _context.TbOrderItems
                .Where(i => i.VendorId == vendorId)
                .Select(i => i.OrderId)
                .Distinct()
                .ToListAsync();

            var orders = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .Where(o => orderIds.Contains(o.Id))
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FullName,
                    ItemsCount = o.OrderItems.Count(i => i.VendorId == vendorId),
                    Total = o.OrderItems.Where(i => i.VendorId == vendorId).Sum(i => i.Total),
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return ApiResponse<List<OrderListDto>>.SuccessResponse(orders);
        }

        public async Task<PagedResponse<List<OrderListDto>>> GetAllOrders(OrderFilterDto filter)
        {
            var query = _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(o => o.Status == filter.Status.Value);

            if (!string.IsNullOrEmpty(filter.CustomerId))
                query = query.Where(o => o.CustomerId == filter.CustomerId);

            if (!string.IsNullOrEmpty(filter.DeliveryAgentId))
                query = query.Where(o => o.DeliveryAgentId == filter.DeliveryAgentId);

            if (filter.FromDate.HasValue)
                query = query.Where(o => o.CreatedAt >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(o => o.CreatedAt <= filter.ToDate.Value);

            var totalCount = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FullName,
                    ItemsCount = o.OrderItems.Count,
                    Total = o.Total,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return PagedResponse<List<OrderListDto>>.SuccessResponse(orders, filter.Page, filter.PageSize, totalCount);
        }

        public async Task<ApiResponse<OrderResponseDto>> UpdateStatus(int id, OrderStatus status)
        {
            var order = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAgent)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Vendor)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return ApiResponse<OrderResponseDto>.FailureResponse("الطلب غير موجود");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            if (status == OrderStatus.Delivered)
            {
                order.DeliveredAt = DateTime.UtcNow;
                order.PaymentStatus = PaymentStatus.Paid;
            }

            await _context.SaveChangesAsync();

            var response = await MapToResponseWithShipment(order);
            return ApiResponse<OrderResponseDto>.SuccessResponse(response, "تم تحديث حالة الطلب");
        }

        public async Task<ApiResponse<OrderResponseDto>> AssignDeliveryAgent(int id, string agentId)
        {
            var order = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Vendor)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return ApiResponse<OrderResponseDto>.FailureResponse("الطلب غير موجود");

            var agent = await _context.Users.FindAsync(agentId);
            if (agent == null)
                return ApiResponse<OrderResponseDto>.FailureResponse("المندوب غير موجود");

            order.DeliveryAgentId = agentId;
            order.Status = OrderStatus.Shipped;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await _context.Entry(order).Reference(o => o.DeliveryAgent).LoadAsync();

            return ApiResponse<OrderResponseDto>.SuccessResponse(MapToResponse(order), "تم تعيين المندوب بنجاح");
        }

        public async Task<ApiResponse<List<OrderListDto>>> GetAgentOrders(string agentId)
        {
            var orders = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .Where(o => o.DeliveryAgentId == agentId)
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FullName,
                    ItemsCount = o.OrderItems.Count,
                    Total = o.Total,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return ApiResponse<List<OrderListDto>>.SuccessResponse(orders);
        }

        public async Task<ApiResponse<OrderResponseDto>> UpdateDeliveryStatus(int id, string agentId, OrderStatus status)
        {
            var order = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAgent)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Vendor)
                .FirstOrDefaultAsync(o => o.Id == id && o.DeliveryAgentId == agentId);

            if (order == null)
                return ApiResponse<OrderResponseDto>.FailureResponse("الطلب غير موجود أو غير مخصص لك");

            // Validate allowed transitions
            var allowedStatuses = new[] { OrderStatus.OutForDelivery, OrderStatus.Delivered };
            if (!allowedStatuses.Contains(status))
                return ApiResponse<OrderResponseDto>.FailureResponse("لا يمكنك تغيير الحالة لهذه القيمة");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            if (status == OrderStatus.Delivered)
            {
                order.DeliveredAt = DateTime.UtcNow;
                order.PaymentStatus = PaymentStatus.Paid;
            }

            await _context.SaveChangesAsync();

            // ✅ أضف await هنا
            var response = await MapToResponseWithShipment(order);
            return ApiResponse<OrderResponseDto>.SuccessResponse(response, "تم تحديث حالة الطلب");
        }

        private static OrderResponseDto MapToResponse(Order o)
        {
            return new OrderResponseDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer?.FullName,
                CustomerPhone = o.Customer?.PhoneNumber,
                ShippingName = o.ShippingName,
                ShippingPhone = o.ShippingPhone,
                ShippingAddress = o.ShippingAddress,
                ShippingCity = o.ShippingCity,
                ShippingNotes = o.ShippingNotes,
                SubTotal = o.SubTotal,
                ShippingCost = o.ShippingCost,
                Discount = o.Discount,
                Tax = o.Tax,
                Total = o.Total,
                Status = o.Status,
                PaymentStatus = o.PaymentStatus,
                PaymentMethod = o.PaymentMethod,
                DeliveryAgentId = o.DeliveryAgentId,
                DeliveryAgentName = o.DeliveryAgent?.FullName,
                CreatedAt = o.CreatedAt,
                DeliveredAt = o.DeliveredAt,
                Items = o.OrderItems.Select(i => new OrderItemResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductNameAr = i.ProductNameAr,
                    ProductNameEn = i.ProductNameEn,
                    ProductImage = i.ProductImage,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Total = i.Total,
                    VendorId = i.VendorId,
                    VendorName = i.Vendor?.FullName
                }).ToList()
            };
        }

        //private async Task<OrderResponseDto> MapToResponseWithShipment(Order o)
        //{
        //    var shipment = await _context.TbShipments
        //        .Include(s => s.VendorOrders)
        //        .FirstOrDefaultAsync(s => s.OrderId == o.Id);

        //    // ✅ FIX: Load OrderItems if not already loaded
        //    if (o.OrderItems == null || !o.OrderItems.Any())
        //    {
        //        await _context.Entry(o)
        //            .Collection(x => x.OrderItems)
        //            .LoadAsync();
        //    }

        //    var response = new OrderResponseDto
        //    {
        //        Id = o.Id,
        //        OrderNumber = o.OrderNumber,
        //        CustomerId = o.CustomerId,
        //        CustomerName = o.Customer?.FullName,
        //        CustomerPhone = o.Customer?.PhoneNumber,
        //        ShippingName = o.ShippingName,
        //        ShippingPhone = o.ShippingPhone,
        //        ShippingAddress = o.ShippingAddress,
        //        ShippingCity = o.ShippingCity,
        //        ShippingNotes = o.ShippingNotes,
        //        SubTotal = o.SubTotal,
        //        ShippingCost = o.ShippingCost,
        //        QRCodePath = o.QRCodePath,
        //        Discount = o.Discount,
        //        Tax = o.Tax,
        //        Total = o.Total,
        //        Status = o.Status,
        //        PaymentStatus = o.PaymentStatus,
        //        PaymentMethod = o.PaymentMethod,
        //        DeliveryAgentId = o.DeliveryAgentId,
        //        DeliveryAgentName = o.DeliveryAgent?.FullName,
        //        CreatedAt = o.CreatedAt,
        //        DeliveredAt = o.DeliveredAt,
        //        Items = o.OrderItems?.Select(i => new OrderItemResponseDto
        //        {
        //            Id = i.Id,
        //            ProductId = i.ProductId,
        //            ProductNameAr = i.ProductNameAr,
        //            ProductNameEn = i.ProductNameEn,
        //            ProductImage = i.ProductImage,
        //            Quantity = i.Quantity,
        //            UnitPrice = i.UnitPrice,
        //            Total = i.Total,
        //            VendorId = i.VendorId,
        //            VendorName = i.Vendor?.FullName
        //        }).ToList() ?? new List<OrderItemResponseDto>(),

        //        ShipmentBarcode = shipment?.ShipmentBarcode,
        //        ShipmentStatus = shipment?.Status,
        //        IsReadyForPickup = shipment?.IsReadyForPickup ?? false,
        //        VendorOrdersCount = shipment?.VendorOrders.Count ?? 0,
        //        CompletedVendorOrders = shipment?.VendorOrders.Count(vo =>
        //            vo.Status == VendorOrderStatus.InWarehouse ||
        //            vo.Status == VendorOrderStatus.Delivered) ?? 0
        //    };

        //    return response;
        //}

        public async Task<ApiResponse> MarkAsVendorSeen(int orderId, string vendorId)
        {
            var order = await _context.TbOrders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            var hasItems = order.OrderItems.Any(i => i.VendorId == vendorId);
            if (!hasItems)
                return ApiResponse.FailureResponse("ليس لديك منتجات في هذا الطلب");

            if (!order.IsVendorSeen)
            {
                order.IsVendorSeen = true;
                order.VendorSeenAt = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            return ApiResponse.SuccessResponse("تم تحديث حالة الطلب");
        }

        public async Task<ApiResponse> ReportDeliveryFailure(string reporterId, ReportDeliveryFailureDto dto)
        {
            var order = await _context.TbOrders
                .FirstOrDefaultAsync(o => o.Id == dto.OrderId);

            if (order == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            // ✅ Mark order as having failure
            order.HasDeliveryFailure = true;
            order.Status = OrderStatus.Processing;
            order.UpdatedAt = DateTime.UtcNow;

            // ✅ Create failure record
            var failure = new DeliveryFailure
            {
                OrderId = dto.OrderId,
                ReportedById = reporterId,
                Reason = (DeliveryFailureReason)dto.Reason,
                OtherReason = dto.OtherReason,
                CreatedAt = DateTime.UtcNow,   // ✅ Correct property
                UpdatedAt = DateTime.UtcNow,   // ✅ Also set UpdatedAt
                IsResolved = false
            };

            await _context.TbDeliveryFailures.AddAsync(failure);

            // ✅ Update Shipment (without UpdatedAt)
            var shipment = await _context.TbShipments
                .FirstOrDefaultAsync(s => s.OrderId == dto.OrderId);

            if (shipment != null)
            {
                shipment.Status = ShipmentStatus.Processing;
            }

            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم تسجيل فشل التوصيل");
        }

        // ✅ NEW: Set Customer Delivery Choice
        public async Task<ApiResponse> SetCustomerDeliveryChoice(SetCustomerChoiceDto dto)
        {
            // Placeholder - implement based on your DeliveryFailure entity
            return ApiResponse.SuccessResponse("تم حفظ اختيار العميل");
        }

        // ✅ NEW: Get Order Delivery Failures
        public async Task<ApiResponse<List<DeliveryFailureDto>>> GetOrderDeliveryFailures(int orderId)
        {
            // Placeholder - return empty list for now
            return ApiResponse<List<DeliveryFailureDto>>.SuccessResponse(new List<DeliveryFailureDto>());
        }

        public async Task<ApiResponse> UpdateVendorOrderStatus(int vendorOrderId, string vendorId, string status)
        {
            var vendorOrder = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.VendorOrders)
                .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId);

            var vendorOrder2 = await _context.TbVendorOrders
       .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId);

            if (vendorOrder == null || vendorOrder.VendorId != vendorId)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            if (vendorOrder.Status != VendorOrderStatus.Pending &&
                vendorOrder.Status != VendorOrderStatus.Assigned)
                return ApiResponse.FailureResponse("لا يمكن تحديث حالة هذا الطلب");

            if (!int.TryParse(status, out int statusValue))
                return ApiResponse.FailureResponse("حالة غير صحيحة");

            vendorOrder.Status = (VendorOrderStatus)statusValue;
            vendorOrder.UpdatedAt = DateTime.UtcNow;

            var shipment = await _context.TbShipments
                .FirstOrDefaultAsync(s => s.Id == vendorOrder.ShipmentId);

            if (shipment != null && shipment.Status == ShipmentStatus.Pending)
            {
                shipment.Status = ShipmentStatus.Processing;
            }
            // ✅ لو VendorOrderStatus = InWarehouse، تحقق هل كل VendorOrders وصلت
            if (vendorOrder.Status == VendorOrderStatus.InWarehouse)
            {
                var allVendorOrders = vendorOrder.Shipment.VendorOrders.ToList();
                var allInWarehouse = allVendorOrders.All(vo =>
                    vo.Status == VendorOrderStatus.InWarehouse ||
                    vo.Status == VendorOrderStatus.Delivered);

            

                if (shipment != null)
                {
                    // ✅ لو كل التجار سلّموا، الشحنة بقت جاهزة
                    if (allInWarehouse)
                    {
                        shipment.Status = ShipmentStatus.ReadyForPickup;
                        shipment.IsReadyForPickup = true;

                        // ✅ عدّل OrderStatus للعميل
                        var order = await _context.TbOrders
                            .FirstOrDefaultAsync(o => o.Id == shipment.OrderId);
                        if (order != null)
                        {
                            order.Status = OrderStatus.Shipped; // جاهز للاستلام
                            order.UpdatedAt = DateTime.UtcNow;
                        }
                    }
                    else
                    {
                        // ✅ بعض التجار سلّموا بس مش كلهم
                        shipment.Status = ShipmentStatus.PartiallyPicked;

                        var order = await _context.TbOrders
                            .FirstOrDefaultAsync(o => o.Id == shipment.OrderId);
                        if (order != null && order.Status == OrderStatus.Pending)
                        {
                            order.Status = OrderStatus.Processing;
                            order.UpdatedAt = DateTime.UtcNow;
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تحديث الحالة بنجاح");
        }

        public async Task<OrderResponseDto> MapToResponseWithShipment(Order o)
        {
            var shipment = await _context.TbShipments
                .Include(s => s.VendorOrders)
                .FirstOrDefaultAsync(s => s.OrderId == o.Id);

            if (o.OrderItems == null || !o.OrderItems.Any())
            {
                await _context.Entry(o)
                    .Collection(x => x.OrderItems)
                    .LoadAsync();
            }

            var response = new OrderResponseDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                CustomerId = o.CustomerId,
                CustomerName = o.Customer?.FullName,
                CustomerPhone = o.Customer?.PhoneNumber,
                ShippingName = o.ShippingName,
                ShippingPhone = o.ShippingPhone,
                ShippingAddress = o.ShippingAddress,
                ShippingCity = o.ShippingCity,
                ShippingNotes = o.ShippingNotes,
                SubTotal = o.SubTotal,
                ShippingCost = o.ShippingCost,
                Discount = o.Discount,
                Tax = o.Tax,
                Total = o.Total,
                Status = o.Status,
                PaymentStatus = o.PaymentStatus,
                PaymentMethod = o.PaymentMethod,
                DeliveryAgentId = o.DeliveryAgentId,
                DeliveryAgentName = o.DeliveryAgent?.FullName,
                CreatedAt = o.CreatedAt,
                DeliveredAt = o.DeliveredAt,
                QRCodePath = o.QRCodePath, // ✅ Include QR code
                Items = o.OrderItems?.Select(i => new OrderItemResponseDto
                {
                    Id = i.Id,
                    ProductId = i.ProductId,
                    ProductNameAr = i.ProductNameAr,
                    ProductNameEn = i.ProductNameEn,
                    ProductImage = i.ProductImage,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Total = i.Total,
                    VendorId = i.VendorId,
                    VendorName = i.Vendor?.FullName
                }).ToList() ?? new List<OrderItemResponseDto>(),

                ShipmentBarcode = shipment?.ShipmentBarcode,
                ShipmentStatus = shipment?.Status,
                IsReadyForPickup = shipment?.IsReadyForPickup ?? false,
                VendorOrdersCount = shipment?.VendorOrders.Count ?? 0,
                CompletedVendorOrders = shipment?.VendorOrders.Count(vo =>
                    vo.Status == VendorOrderStatus.InWarehouse ||
                    vo.Status == VendorOrderStatus.Delivered) ?? 0
            };

            return response;
        }

        // ✅ Add this method
        public async Task<OrderResponseDto> GetOrderByNumberAsync(string orderNumber)
        {
            var order = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAgent)
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Vendor)
                .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

            if (order == null)
                throw new Exception("Order not found");

            return await MapToResponseWithShipment(order);
        }

        public async Task<ApiResponse<List<DeliveryFailureDto>>> GetUnresolvedDeliveryFailures()
        {
            try
            {
                var failures = await _context.TbDeliveryFailures
                    .Include(f => f.Order)
                    .Include(f => f.ReportedBy)
                    .Where(f => !f.IsResolved)
                    .OrderByDescending(f => f.CreatedAt)
                    .ToListAsync(); // ✅ Execute query FIRST

                // ✅ Then map in memory (not in SQL)
                var result = failures.Select(f => new DeliveryFailureDto
                {
                    Id = f.Id,
                    OrderId = f.OrderId,
                    OrderNumber = f.Order.OrderNumber,
                    Reason = f.Reason,
                    ReasonAr = GetFailureReasonAr(f.Reason),
                    OtherReason = f.OtherReason,
                    CustomerChoice = f.CustomerChoice,
                    CustomerChoiceAr = f.CustomerChoice.HasValue
                        ? GetDeliveryOptionAr(f.CustomerChoice.Value)
                        : null,
                    CustomerNotes = f.CustomerNotes,
                    IsResolved = f.IsResolved,
                    ReportedById = f.ReportedById,
                    ReportedByName = f.ReportedBy != null ? f.ReportedBy.FullName : "Unknown",
                    CreatedAt = f.CreatedAt,
                    ResolvedAt = f.ResolvedAt
                }).ToList();

                return ApiResponse<List<DeliveryFailureDto>>.SuccessResponse(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ GetUnresolvedDeliveryFailures Error: {ex.Message}");
                return ApiResponse<List<DeliveryFailureDto>>.FailureResponse($"حدث خطأ: {ex.Message}");
            }
        }

        // ✅ Helper methods
        private string GetFailureReasonAr(DeliveryFailureReason reason)
        {
            return reason switch
            {
                DeliveryFailureReason.CustomerNotAvailable => "العميل غير موجود",
                DeliveryFailureReason.WrongAddress => "العنوان غير صحيح",
                DeliveryFailureReason.CustomerRefused => "العميل رفض الاستلام",
                DeliveryFailureReason.CustomerRequestedDelay => "العميل طلب التأجيل",
                DeliveryFailureReason.PhoneNotAnswered => "الهاتف لا يرد",
                DeliveryFailureReason.AreaNotAccessible => "المنطقة يصعب الوصول إليها",
                DeliveryFailureReason.Other => "سبب آخر",
                _ => "غير معروف"
            };
        }
        private string GetDeliveryOptionAr(DeliveryOption option)
        {
            return option switch
            {
                DeliveryOption.HomeDelivery => "استلام من المنزل",
                DeliveryOption.PickupFromCompany => "استلام من شركة الشحن",
                _ => "غير معروف"
            };
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
        }

        private static string GenerateShipmentBarcode()
        {
            return $"SHIP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
        }

        private static string GenerateVendorOrderBarcode(int shipmentId)
        {
            return $"VO-{shipmentId}-{Guid.NewGuid().ToString()[..4].ToUpper()}";
        }

        private static string GenerateItemBarcode(int shipmentId, int index)
        {
            return $"ITEM-{shipmentId}-{index:D3}";
        }
    }
}