using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs.MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class ShippingRepo : IShipping
    {
        private readonly MarketPlaceDbContext _context;

        public ShippingRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        #region Shipment

        public async Task<ApiResponse<ShipmentDetailsDto>> GetShipmentById(int id)
        {
            var shipment = await _context.TbShipments
                .Include(s => s.Order)
                .Include(s => s.VendorOrders)
                    .ThenInclude(vo => vo.Items)
                .Include(s => s.VendorOrders)
                    .ThenInclude(vo => vo.DeliveryAgent)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shipment == null)
                return ApiResponse<ShipmentDetailsDto>.FailureResponse("الشحنة غير موجودة");

            return ApiResponse<ShipmentDetailsDto>.SuccessResponse(MapToShipmentDetails(shipment));
        }

        public async Task<ApiResponse<ShipmentDetailsDto>> GetShipmentByBarcode(string barcode)
        {
            var shipment = await _context.TbShipments
                .Include(s => s.Order)
                .Include(s => s.VendorOrders)
                    .ThenInclude(vo => vo.Items)
                .Include(s => s.VendorOrders)
                    .ThenInclude(vo => vo.DeliveryAgent)
                .FirstOrDefaultAsync(s => s.ShipmentBarcode == barcode);

            if (shipment == null)
                return ApiResponse<ShipmentDetailsDto>.FailureResponse("الشحنة غير موجودة");

            return ApiResponse<ShipmentDetailsDto>.SuccessResponse(MapToShipmentDetails(shipment));
        }

        // MarketPlace.Infrastructure/Repositories/ShippingRepo.cs

        public async Task<PagedResponse<List<ShipmentListDto>>> GetAllShipments(ShipmentFilterDto filter)
        {
            var query = _context.TbShipments
                .Include(s => s.Order)
                .Include(s => s.VendorOrders)
                .AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(s => s.Status == filter.Status.Value);

            if (!string.IsNullOrEmpty(filter.CustomerId))
                query = query.Where(s => s.CustomerId == filter.CustomerId);

            if (filter.FromDate.HasValue)
                query = query.Where(s => s.CreatedAt >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(s => s.CreatedAt <= filter.ToDate.Value);

            var totalCount = await query.CountAsync();

            var shipments = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => new ShipmentListDto
                {
                    Id = s.Id,
                    ShipmentBarcode = s.ShipmentBarcode,
                    OrderNumber = s.Order.OrderNumber,
                    CustomerName = s.CustomerName,
                    CustomerPhone = s.CustomerPhone,
                    ShippingAddress = s.ShippingAddress,
                    ShippingCity = s.ShippingCity,
                    VendorOrdersCount = s.VendorOrders.Count,
                    CompletedVendorOrders = s.VendorOrders.Count(vo =>
                        vo.Status == VendorOrderStatus.InWarehouse ||
                        vo.Status == VendorOrderStatus.Delivered),
                    Status = s.Status,
                    IsReadyForPickup = s.IsReadyForPickup,
                    HasDeliveryFailure = s.Order.HasDeliveryFailure,
                    CreatedAt = s.CreatedAt
                })
                .ToListAsync();

            return PagedResponse<List<ShipmentListDto>>.SuccessResponse(shipments, filter.Page, filter.PageSize, totalCount);
        }

        public async Task<ApiResponse> UpdateShipmentStatus(int shipmentId, ShipmentStatus status)
        {
            var shipment = await _context.TbShipments.FindAsync(shipmentId);
            if (shipment == null)
                return ApiResponse.FailureResponse("الشحنة غير موجودة");

            shipment.Status = status;
            if (status == ShipmentStatus.Delivered)
                shipment.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تحديث حالة الشحنة");
        }

        // MarketPlace.Infrastructure/Repositories/ShippingRepo.cs

        public async Task<ApiResponse> MarkReadyForPickup(int shipmentId)
        {
            var shipment = await _context.TbShipments
                .Include(s => s.VendorOrders)
                .Include(s => s.Order)
                    .ThenInclude(o => o.WarehouseOrder) // ✅ Add this
                .FirstOrDefaultAsync(s => s.Id == shipmentId);

            if (shipment == null)
                return ApiResponse.FailureResponse("الشحنة غير موجودة");

            // Check if all vendor orders are in warehouse
            var allInWarehouse = shipment.VendorOrders.All(vo => vo.Status == VendorOrderStatus.InWarehouse);
            if (!allInWarehouse)
                return ApiResponse.FailureResponse("لم تصل جميع المنتجات للمخزن بعد");

            shipment.IsReadyForPickup = true;
            shipment.Status = ShipmentStatus.ReadyForPickup;

            // Update main order status
            var order = shipment.Order;
            if (order != null)
            {
                order.Status = OrderStatus.Shipped;

                // ✅ NEW: Update WarehouseOrder status
                if (order.WarehouseOrder != null)
                {
                    order.WarehouseOrder.Status = WarehouseOrderStatus.ReadyForPickup;
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("الشحنة جاهزة للاستلام من المخزن");
        }

        public async Task<ApiResponse> MarkShipmentDelivered(int shipmentId)
        {
            var shipment = await _context.TbShipments
                .Include(s => s.VendorOrders)
                .Include(s => s.Order)
                 .ThenInclude(o => o.WarehouseOrder)
                .FirstOrDefaultAsync(s => s.Id == shipmentId);

            if (shipment == null)
                return ApiResponse.FailureResponse("الشحنة غير موجودة");

            shipment.Status = ShipmentStatus.Delivered;
            shipment.CompletedAt = DateTime.UtcNow;

            // Update all vendor orders
            foreach (var vo in shipment.VendorOrders)
            {
                vo.Status = VendorOrderStatus.Delivered;
                vo.DeliveredAt = DateTime.UtcNow;
            }

            // Update main order
            var order = shipment.Order;
            if (order != null)
            {
                order.Status = OrderStatus.Delivered;
                order.DeliveredAt = DateTime.UtcNow;
                order.PaymentStatus = PaymentStatus.Paid;

                // ✅ Clear failure flag
                order.HasDeliveryFailure = false;

                // ✅ Resolve all failures
                var failures = await _context.TbDeliveryFailures
                    .Where(f => f.OrderId == order.Id && !f.IsResolved)
                    .ToListAsync();

                foreach (var failure in failures)
                {
                    failure.IsResolved = true;
                    failure.ResolvedAt = DateTime.UtcNow;
                    // ResolvedById can be null since it's shipping employee
                }

                if (order.WarehouseOrder != null)
                {
                    order.WarehouseOrder.Status = WarehouseOrderStatus.PickedUp;
                    order.WarehouseOrder.PickedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تسليم الشحنة للعميل");
        }

        #endregion

        #region VendorOrder

        public async Task<ApiResponse<VendorOrderDto>> GetVendorOrderById(int id)
        {
            var vendorOrder = await _context.TbVendorOrders
       .Include(vo => vo.Shipment)
           .ThenInclude(s => s.Order)
       .Include(vo => vo.Shipment)
           .ThenInclude(s => s.VendorOrders) // ✅ Add this
       .Include(vo => vo.Vendor)
       .Include(vo => vo.DeliveryAgent)
       .Include(vo => vo.Items)
       .FirstOrDefaultAsync(vo => vo.Id == id);

            if (vendorOrder == null)
                return ApiResponse<VendorOrderDto>.FailureResponse("الطلب غير موجود");

            return ApiResponse<VendorOrderDto>.SuccessResponse(MapToVendorOrderDto(vendorOrder));
        }

        public async Task<ApiResponse<VendorOrderDto>> GetVendorOrderByBarcode(string barcode)
        {
            var vendorOrder = await _context.TbVendorOrders
       .Include(vo => vo.Shipment)
           .ThenInclude(s => s.Order)
       .Include(vo => vo.Shipment)
           .ThenInclude(s => s.VendorOrders) // ✅ Add this
       .Include(vo => vo.Vendor)
       .Include(vo => vo.DeliveryAgent)
       .Include(vo => vo.Items)
       .FirstOrDefaultAsync(vo => vo.VendorOrderBarcode == barcode);

            if (vendorOrder == null)
                return ApiResponse<VendorOrderDto>.FailureResponse("الطلب غير موجود");

            return ApiResponse<VendorOrderDto>.SuccessResponse(MapToVendorOrderDto(vendorOrder));
        }

        public async Task<PagedResponse<List<VendorOrderDto>>> GetAllVendorOrders(VendorOrderFilterDto filter)
        {
            var query = _context.TbVendorOrders
       .Include(vo => vo.Shipment)
           .ThenInclude(s => s.Order)
       .Include(vo => vo.Shipment)
           .ThenInclude(s => s.VendorOrders) // ✅ Add this
       .Include(vo => vo.Vendor)
       .Include(vo => vo.DeliveryAgent)
       .Include(vo => vo.Items)
       .AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(vo => vo.Status == filter.Status.Value);

            if (!string.IsNullOrEmpty(filter.VendorId))
                query = query.Where(vo => vo.VendorId == filter.VendorId);

            if (!string.IsNullOrEmpty(filter.DeliveryAgentId))
                query = query.Where(vo => vo.DeliveryAgentId == filter.DeliveryAgentId);

            if (filter.DeliveryType.HasValue)
                query = query.Where(vo => vo.DeliveryType == filter.DeliveryType.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(vo => vo.CreatedAt >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(vo => vo.CreatedAt <= filter.ToDate.Value);

            var totalCount = await query.CountAsync();

            var vendorOrders = await query
                .OrderByDescending(vo => vo.CreatedAt)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            var dtos = vendorOrders.Select(MapToVendorOrderDto).ToList();

            return PagedResponse<List<VendorOrderDto>>.SuccessResponse(dtos, filter.Page, filter.PageSize, totalCount);
        }

        public async Task<ApiResponse<List<VendorOrderDto>>> GetPendingVendorOrders()
        {
            var vendorOrders = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.Order)
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.VendorOrders) // ✅ Include all vendor orders to count
                .Include(vo => vo.Vendor)
                .Include(vo => vo.Items)
                .Where(vo => vo.Status == VendorOrderStatus.Assigned &&
                             vo.DeliveryAgentId == null)
                .OrderBy(vo => vo.CreatedAt)
                .ToListAsync();

            var dtos = vendorOrders.Select(vo => {
                // ✅ Calculate shipping share based on percentage
                decimal shippingShare = 0;
                if (vo.Shipment?.Order != null && vo.Shipment.VendorOrders != null)
                {
                    var orderSubTotal = vo.Shipment.VendorOrders
                        .SelectMany(v => v.Items)
                        .Sum(i => i.Total);

                    var vendorItemsSubTotal = vo.Items.Sum(i => i.Total);

                    if (orderSubTotal > 0)
                    {
                        var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                        shippingShare = vo.Shipment.Order.ShippingCost * vendorPercentage;
                    }
                }

                return new VendorOrderDto
                {
                    Id = vo.Id,
                    VendorOrderBarcode = vo.VendorOrderBarcode,
                    ShipmentId = vo.ShipmentId,
                    VendorId = vo.VendorId,
                    VendorName = vo.VendorName,
                    VendorPhone = vo.VendorPhone,
                    VendorAddress = vo.VendorAddress,
                    DeliveryAgentId = vo.DeliveryAgentId,
                    TotalAmount = vo.Items.Sum(i => i.Total) + shippingShare,
                    DeliveryAgentName = vo.DeliveryAgent?.FullName,
                    DeliveryAgentPhone = vo.DeliveryAgent?.PhoneNumber,
                    DeliveryType = vo.DeliveryType,
                    Status = vo.Status,
                    CreatedAt = vo.CreatedAt,
                    PickedAt = vo.PickedAt,
                    DeliveredAt = vo.DeliveredAt,
                    Items = vo.Items.Select(i => new VendorOrderItemDto
                    {
                        Id = i.Id,
                        ItemBarcode = i.ItemBarcode,
                        ProductId = i.ProductId,
                        ProductNameAr = i.ProductNameAr,
                        ProductNameEn = i.ProductNameEn,
                        ProductImage = i.ProductImage,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        Total = i.Total
                    }).ToList()
                };
            }).ToList();

            return ApiResponse<List<VendorOrderDto>>.SuccessResponse(dtos);
        }

        #endregion

        #region Shipping Employee

        public async Task<ApiResponse> AssignDeliveryAgent(AssignDeliveryAgentDto dto)
        {
            var vendorOrder = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                .FirstOrDefaultAsync(vo => vo.Id == dto.VendorOrderId);

            if (vendorOrder == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            var agent = await _context.Users.FindAsync(dto.DeliveryAgentId);
            if (agent == null)
                return ApiResponse.FailureResponse("المندوب غير موجود");

            vendorOrder.DeliveryAgentId = dto.DeliveryAgentId;
            vendorOrder.DeliveryType = dto.DeliveryType;
            vendorOrder.Status = VendorOrderStatus.Assigned;

            // Update shipment status
            vendorOrder.Shipment.Status = ShipmentStatus.Processing;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تعيين المندوب بنجاح");
        }

        public async Task<ApiResponse> BulkAssignDeliveryAgent(BulkAssignDto dto)
        {
            var vendorOrders = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                .Where(vo => dto.VendorOrderIds.Contains(vo.Id))
                .ToListAsync();

            if (!vendorOrders.Any())
                return ApiResponse.FailureResponse("لم يتم العثور على أي طلبات");

            var agent = await _context.Users.FindAsync(dto.DeliveryAgentId);
            if (agent == null)
                return ApiResponse.FailureResponse("المندوب غير موجود");

            foreach (var vo in vendorOrders)
            {
                vo.DeliveryAgentId = dto.DeliveryAgentId;
                vo.DeliveryType = dto.DeliveryType;
                vo.Status = VendorOrderStatus.Assigned;
                vo.Shipment.Status = ShipmentStatus.Processing;
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse($"تم تعيين المندوب لـ {vendorOrders.Count} طلب");
        }

        public async Task<ApiResponse<List<DeliveryAgentDto>>> GetAvailableDeliveryAgents()
        {
            var agents = await _context.Users
                .Where(u => _context.UserRoles
                    .Any(ur => ur.UserId == u.Id &&
                         _context.Roles.Any(r => r.Id == ur.RoleId && r.Name == "DeliveryAgent")))
                .Select(u => new DeliveryAgentDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    PhoneNumber = u.PhoneNumber,
                    ActiveTasksCount = _context.TbVendorOrders
                        .Count(vo => vo.DeliveryAgentId == u.Id &&
                               vo.Status != VendorOrderStatus.Delivered &&
                               vo.Status != VendorOrderStatus.Cancelled),
                    CompletedTasksToday = _context.TbVendorOrders
                        .Count(vo => vo.DeliveryAgentId == u.Id &&
                               vo.Status == VendorOrderStatus.Delivered &&
                               vo.DeliveredAt.HasValue &&
                               vo.DeliveredAt.Value.Date == DateTime.UtcNow.Date)
                })
                .ToListAsync();

            return ApiResponse<List<DeliveryAgentDto>>.SuccessResponse(agents);
        }

        #endregion

        #region Delivery Agent

        // MarketPlace.Infrastructure/Repositories/ShippingRepo.cs

        public async Task<ApiResponse<List<DeliveryAgentTaskDto>>> GetAgentTasks(string agentId)
        {
            var tasks = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.Order)
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.VendorOrders)
                        .ThenInclude(v => v.Items) // ✅ لازم تضيف الـ Items
                .Include(vo => vo.Vendor)
                .Include(vo => vo.Items)
                .Where(vo => vo.DeliveryAgentId == agentId &&
                       vo.Status != VendorOrderStatus.Delivered &&
                       vo.Status != VendorOrderStatus.Cancelled &&
                       vo.Status != VendorOrderStatus.InWarehouse)
                .OrderBy(vo => vo.Status)
                .ThenBy(vo => vo.CreatedAt)
                .ToListAsync();

            var dtos = tasks.Select(vo => {
                // ✅ Calculate shipping share بالنسبة
                decimal shippingShare = 0;
                if (vo.Shipment?.Order != null && vo.Shipment.VendorOrders != null)
                {
                    var orderSubTotal = vo.Shipment.VendorOrders
                        .SelectMany(v => v.Items)
                        .Sum(i => i.Total);

                    var vendorItemsSubTotal = vo.Items.Sum(i => i.Total);

                    if (orderSubTotal > 0)
                    {
                        var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                        shippingShare = vo.Shipment.Order.ShippingCost * vendorPercentage;
                    }
                }

                return new DeliveryAgentTaskDto
                {
                    VendorOrderId = vo.Id,
                    VendorOrderBarcode = vo.VendorOrderBarcode,
                    ShipmentBarcode = vo.Shipment.ShipmentBarcode,
                    OrderId = vo.Shipment.OrderId,
                    VendorName = vo.VendorName,
                    VendorPhone = vo.VendorPhone,
                    VendorAddress = vo.VendorAddress,
                    CustomerName = vo.Shipment.CustomerName,
                    CustomerPhone = vo.Shipment.CustomerPhone,
                    ShippingAddress = vo.Shipment.ShippingAddress,
                    ShippingCity = vo.Shipment.ShippingCity,
                    DeliveryType = vo.DeliveryType,
                    Status = vo.Status,
                    ItemsCount = vo.Items.Count,
                    TotalAmount = vo.Items.Sum(i => i.Total) + shippingShare,
                    IsAgentHeadingToVendor = vo.IsAgentHeadingToVendor,
                    Items = vo.Items.Select(i => new VendorOrderItemDto
                    {
                        Id = i.Id,
                        ItemBarcode = i.ItemBarcode,
                        ProductId = i.ProductId,
                        ProductNameAr = i.ProductNameAr,
                        ProductNameEn = i.ProductNameEn,
                        ProductImage = i.ProductImage,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        Total = i.Total
                    }).ToList()
                };
            }).ToList();

            return ApiResponse<List<DeliveryAgentTaskDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse> AgentHeadingToVendor(int vendorOrderId, string agentId)
        {
            var vendorOrder = await _context.TbVendorOrders
                .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId && vo.DeliveryAgentId == agentId);

            if (vendorOrder == null)
                return ApiResponse.FailureResponse("الطلب غير موجود أو غير مخصص لك");

            if (vendorOrder.Status != VendorOrderStatus.Assigned)
                return ApiResponse.FailureResponse("الطلب ليس في حالة تعيين");

            vendorOrder.IsAgentHeadingToVendor = true;
            vendorOrder.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تحديث الحالة - التاجر سيرى أنك في الطريق");
        }

        public async Task<ApiResponse> PickFromVendor(int vendorOrderId, string agentId)
        {
            var vendorOrder = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.VendorOrders)
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.Order)
                .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId && vo.DeliveryAgentId == agentId);

            if (vendorOrder == null)
                return ApiResponse.FailureResponse("الطلب غير موجود أو غير مخصص لك");

            if (vendorOrder.Status != VendorOrderStatus.Assigned)
                return ApiResponse.FailureResponse("لا يمكن تحديث حالة هذا الطلب");

            vendorOrder.Status = VendorOrderStatus.PickedFromVendor;
            vendorOrder.PickedAt = DateTime.UtcNow;

            var shipment = vendorOrder.Shipment;

            // ✅ Check if all vendor orders are picked
            var allPicked = shipment.VendorOrders.All(vo =>
                vo.Status == VendorOrderStatus.PickedFromVendor ||
                vo.Status == VendorOrderStatus.InWarehouse ||
                vo.Status == VendorOrderStatus.Delivered ||
                vo.Id == vendorOrderId);

            if (allPicked)
            {
                // ✅ Check if ALL are DirectToCustomer
                var allDirectToCustomer = shipment.VendorOrders.All(vo =>
                    vo.DeliveryType == DeliveryType.DirectToCustomer);

                if (allDirectToCustomer)
                {
                    // ✅ All direct → OutForDelivery
                    shipment.Status = ShipmentStatus.OutForDelivery;

                    var order = shipment.Order;
                    if (order != null)
                    {
                        order.Status = OrderStatus.OutForDelivery;
                        order.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    // ✅ Some/all to warehouse → PartiallyPicked
                    shipment.Status = ShipmentStatus.PartiallyPicked;

                    var order = shipment.Order;
                    if (order != null && order.Status == OrderStatus.Pending)
                    {
                        order.Status = OrderStatus.Processing;
                        order.UpdatedAt = DateTime.UtcNow;
                    }
                }
            }
            else
            {
                // ✅ Not all picked yet → Processing or PartiallyPicked
                shipment.Status = ShipmentStatus.PartiallyPicked;
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تأكيد استلام المنتجات من التاجر");
        }

        public async Task<ApiResponse> DeliverToWarehouse(int vendorOrderId, string agentId)
        {
            var vendorOrder = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.VendorOrders)
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.Order)
                        .ThenInclude(o => o.WarehouseOrder) // ✅ Add this
                .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId && vo.DeliveryAgentId == agentId);

            if (vendorOrder == null)
                return ApiResponse.FailureResponse("الطلب غير موجود أو غير مخصص لك");

            // ✅ Must be ToWarehouse type
            if (vendorOrder.DeliveryType != DeliveryType.ToWarehouse)
                return ApiResponse.FailureResponse("هذا الطلب ليس للتوصيل للمخزن");

            if (vendorOrder.Status != VendorOrderStatus.PickedFromVendor)
                return ApiResponse.FailureResponse("يجب استلام المنتجات من التاجر أولاً");

            vendorOrder.Status = VendorOrderStatus.InWarehouse;
            vendorOrder.DeliveredAt = DateTime.UtcNow;

            var shipment = vendorOrder.Shipment;

            // ✅ Check if ALL vendor orders are in warehouse
            var allInWarehouse = shipment.VendorOrders.All(vo =>
                vo.Status == VendorOrderStatus.InWarehouse ||
                vo.Status == VendorOrderStatus.Delivered ||
                vo.Id == vendorOrderId);

            if (allInWarehouse)
            {
                // ✅ All in warehouse → ReadyForPickup
                shipment.Status = ShipmentStatus.ReadyForPickup;
                shipment.IsReadyForPickup = true;

                var order = shipment.Order;
                if (order != null)
                {
                    order.Status = OrderStatus.Shipped; // جاهز للاستلام
                    order.UpdatedAt = DateTime.UtcNow;

                    // ✅ NEW: Update WarehouseOrder status
                    if (order.WarehouseOrder != null)
                    {
                        order.WarehouseOrder.Status = WarehouseOrderStatus.ReadyForPickup;
                    }
                }
            }
            else
            {
                // ✅ Some still pending → PartiallyPicked
                shipment.Status = ShipmentStatus.PartiallyPicked;
            }

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تسليم المنتجات للمخزن بنجاح");
        }

        public async Task<ApiResponse> DeliverToCustomer(int vendorOrderId, string agentId)
        {
            try
            {

                var vendorOrder = await _context.TbVendorOrders
                    .Include(vo => vo.Shipment)
                        .ThenInclude(s => s.VendorOrders)
                    .Include(vo => vo.Shipment)
                        .ThenInclude(s => s.Order)
                    .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId && vo.DeliveryAgentId == agentId);

                if (vendorOrder == null)
                    return ApiResponse.FailureResponse("الطلب غير موجود أو غير مخصص لك");

                if (vendorOrder.Status != VendorOrderStatus.PickedFromVendor &&
                    vendorOrder.Status != VendorOrderStatus.OutForDelivery)
                    return ApiResponse.FailureResponse("يجب استلام المنتجات أولاً");

                if (vendorOrder.DeliveryType != DeliveryType.DirectToCustomer)
                    return ApiResponse.FailureResponse("هذا الطلب للتسليم في المخزن");

                vendorOrder.Status = VendorOrderStatus.Delivered;
                vendorOrder.DeliveredAt = DateTime.UtcNow;

                var allDelivered = vendorOrder.Shipment.VendorOrders
                    .All(vo => vo.Status == VendorOrderStatus.Delivered || vo.Id == vendorOrderId);

                if (allDelivered)
                {
                    vendorOrder.Shipment.Status = ShipmentStatus.Delivered;
                    vendorOrder.Shipment.CompletedAt = DateTime.UtcNow;

                    var order = vendorOrder.Shipment.Order;
                    if (order != null)
                    {
                        order.Status = OrderStatus.Delivered;
                        order.DeliveredAt = DateTime.UtcNow;
                        order.PaymentStatus = PaymentStatus.Paid;

                        // ✅ CRITICAL: Clear the failure flag
                        order.HasDeliveryFailure = false;

                        // ✅ Mark all failures as resolved
                        var failures = await _context.TbDeliveryFailures
                            .Where(f => f.OrderId == order.Id && !f.IsResolved)
                            .ToListAsync();

                        foreach (var failure in failures)
                        {
                            failure.IsResolved = true;
                            failure.ResolvedAt = DateTime.UtcNow;
                            failure.ResolvedById = agentId;
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return ApiResponse.SuccessResponse("تم تسليم المنتجات للعميل");
            }
            catch (Exception ex)
            {
                throw new Exception();
            }

        }
        #endregion

        #region Vendor

        public async Task<ApiResponse<List<VendorPendingOrderDto>>> GetVendorPendingOrders(string vendorId)
        {
            return await BuildVendorOrdersResponse(vendorId, includeCompleted: false);
        }

        public async Task<ApiResponse<List<VendorPendingOrderDto>>> GetVendorAllOrders(string vendorId)
        {
            return await BuildVendorOrdersResponse(vendorId, includeCompleted: true);
        }

        private async Task<ApiResponse<List<VendorPendingOrderDto>>> BuildVendorOrdersResponse(string vendorId, bool includeCompleted)
        {
            var query = _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                .Include(vo => vo.Items)
                .Include(vo => vo.DeliveryAgent)
                .Where(vo => vo.VendorId == vendorId);

            if (!includeCompleted)
                query = query.Where(vo =>
                    vo.Status != VendorOrderStatus.Delivered &&
                    vo.Status != VendorOrderStatus.Cancelled);

            var raw = await query.OrderByDescending(vo => vo.CreatedAt).ToListAsync();

            var dtos = raw.Select(vo => new VendorPendingOrderDto
            {
                VendorOrderId = vo.Id,
                VendorOrderBarcode = vo.VendorOrderBarcode,
                ShipmentBarcode = vo.Shipment.ShipmentBarcode,
                CustomerName = vo.Shipment.CustomerName,
                ShippingCity = vo.Shipment.ShippingCity ?? "",
                Status = vo.Status,
                IsAgentHeadingToVendor = vo.IsAgentHeadingToVendor,
                DeliveryAgentName = vo.DeliveryAgent?.FullName,
                DeliveryAgentPhone = vo.DeliveryAgent?.PhoneNumber,
                CreatedAt = vo.CreatedAt,
                ItemsCount = vo.Items.Count,
                TotalAmount = vo.Items.Sum(i => i.Total),
                Items = vo.Items.Select(i => new VendorOrderItemDto
                {
                    Id = i.Id,
                    ItemBarcode = i.ItemBarcode,
                    ProductId = i.ProductId,
                    ProductNameAr = i.ProductNameAr,
                    ProductNameEn = i.ProductNameEn,
                    ProductImage = i.ProductImage,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Total = i.Total
                }).ToList()
            }).ToList();

            return ApiResponse<List<VendorPendingOrderDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse> ConfirmHandoverToAgent(int vendorOrderId, string vendorId)
        {
            var vendorOrder = await _context.TbVendorOrders
                .FirstOrDefaultAsync(vo => vo.Id == vendorOrderId && vo.VendorId == vendorId);

            if (vendorOrder == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            if (vendorOrder.Status != VendorOrderStatus.Assigned)
                return ApiResponse.FailureResponse("الطلب ليس في حالة انتظار التسليم للمندوب");

            vendorOrder.Status = VendorOrderStatus.PickedFromVendor;
            vendorOrder.PickedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return ApiResponse.SuccessResponse("تم تأكيد تسليم المنتجات للمندوب");
        }

        #endregion

        #region Barcode

        public async Task<ApiResponse<object>> ScanBarcode(string barcode)
        {
            // Check Shipment
            var shipment = await _context.TbShipments
                .Include(s => s.VendorOrders)
                .FirstOrDefaultAsync(s => s.ShipmentBarcode == barcode);

            if (shipment != null)
            {
                return ApiResponse<object>.SuccessResponse(new
                {
                    Type = "Shipment",
                    Data = MapToShipmentDetails(shipment)
                });
            }

            // Check VendorOrder
            var vendorOrder = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                .Include(vo => vo.Items)
                .FirstOrDefaultAsync(vo => vo.VendorOrderBarcode == barcode);

            if (vendorOrder != null)
            {
                return ApiResponse<object>.SuccessResponse(new
                {
                    Type = "VendorOrder",
                    Data = MapToVendorOrderDto(vendorOrder)
                });
            }

            // Check Item
            var item = await _context.TbVendorOrderItems
                .Include(i => i.VendorOrder)
                    .ThenInclude(vo => vo.Shipment)
                .FirstOrDefaultAsync(i => i.ItemBarcode == barcode);

            if (item != null)
            {
                return ApiResponse<object>.SuccessResponse(new
                {
                    Type = "Item",
                    Data = new VendorOrderItemDto
                    {
                        Id = item.Id,
                        ItemBarcode = item.ItemBarcode,
                        ProductId = item.ProductId,
                        ProductNameAr = item.ProductNameAr,
                        ProductNameEn = item.ProductNameEn,
                        ProductImage = item.ProductImage,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        Total = item.Total
                    }
                });
            }

            return ApiResponse<object>.FailureResponse("الباركود غير موجود");
        }

        #endregion

        #region Private Helpers

        private static ShipmentDetailsDto MapToShipmentDetails(Shipment s)
        {
            return new ShipmentDetailsDto
            {
                Id = s.Id,
                ShipmentBarcode = s.ShipmentBarcode,
                OrderId = s.OrderId,
                OrderNumber = s.Order?.OrderNumber ?? "",
                CustomerId = s.CustomerId,
                CustomerName = s.CustomerName,
                CustomerPhone = s.CustomerPhone,
                ShippingAddress = s.ShippingAddress,
                ShippingCity = s.ShippingCity,
                Status = s.Status,
                IsReadyForPickup = s.IsReadyForPickup,
                CreatedAt = s.CreatedAt,
                CompletedAt = s.CompletedAt,
                TotalAmount = s.VendorOrders.SelectMany(vo => vo.Items).Sum(i => i.Total),
                VendorOrders = s.VendorOrders.Select(MapToVendorOrderDto).ToList()
            };
        }

        public async Task<ApiResponse<AgentOrdersSummaryDto>> GetAgentOrdersSummary(string agentId)
        {
            var vendorOrders = await _context.TbVendorOrders
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.Order) // ✅ Include Order
                .Include(vo => vo.Shipment)
                    .ThenInclude(s => s.VendorOrders) // ✅ Include VendorOrders
                        .ThenInclude(v => v.Items) // ✅ Include Items عشان نحسب النسبة
                .Include(vo => vo.Items)
                .Where(vo => vo.DeliveryAgentId == agentId)
                .OrderByDescending(vo => vo.CreatedAt)
                .ToListAsync();

            var summary = new AgentOrdersSummaryDto
            {
                AgentId = agentId,
                TotalOrders = vendorOrders.Count,
                DeliveredOrders = vendorOrders.Count(vo => vo.Status == VendorOrderStatus.Delivered),
                PendingOrders = vendorOrders.Count(vo => vo.Status == VendorOrderStatus.Assigned),
                TotalAmount = vendorOrders
                    .Where(vo => vo.Status == VendorOrderStatus.Delivered)
                    .Sum(vo => {
                        // ✅ حساب الشحن بالنسبة
                        decimal shippingShare = 0;
                        if (vo.Shipment?.Order != null && vo.Shipment.VendorOrders != null)
                        {
                            var orderSubTotal = vo.Shipment.VendorOrders
                                .SelectMany(v => v.Items)
                                .Sum(i => i.Total);

                            var vendorItemsSubTotal = vo.Items.Sum(i => i.Total);

                            if (orderSubTotal > 0)
                            {
                                var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                                shippingShare = vo.Shipment.Order.ShippingCost * vendorPercentage;
                            }
                        }

                        return vo.Items.Sum(i => i.Total) + shippingShare;
                    }),
                Orders = vendorOrders.Select(vo => {
                    // ✅ حساب الشحن بالنسبة
                    decimal shippingShare = 0;
                    if (vo.Shipment?.Order != null && vo.Shipment.VendorOrders != null)
                    {
                        var orderSubTotal = vo.Shipment.VendorOrders
                            .SelectMany(v => v.Items)
                            .Sum(i => i.Total);

                        var vendorItemsSubTotal = vo.Items.Sum(i => i.Total);

                        if (orderSubTotal > 0)
                        {
                            var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                            shippingShare = vo.Shipment.Order.ShippingCost * vendorPercentage;
                        }
                    }

                    return new AgentOrderDetailDto
                    {
                        VendorOrderId = vo.Id,
                        VendorOrderBarcode = vo.VendorOrderBarcode,
                        ShipmentBarcode = vo.Shipment.ShipmentBarcode,
                        CustomerName = vo.Shipment.CustomerName,
                        CustomerPhone = vo.Shipment.CustomerPhone,
                        ShippingAddress = vo.Shipment.ShippingAddress,
                        ShippingCity = vo.Shipment.ShippingCity,
                        Status = vo.Status,
                        DeliveryType = vo.DeliveryType,
                        TotalAmount = vo.Items.Sum(i => i.Total) + shippingShare, // ✅ مع الشحن
                        ItemsCount = vo.Items.Count,
                        PickedAt = vo.PickedAt,
                        DeliveredAt = vo.DeliveredAt,
                        CreatedAt = vo.CreatedAt
                    };
                }).ToList()
            };

            return ApiResponse<AgentOrdersSummaryDto>.SuccessResponse(summary);
        }

        private static VendorOrderDto MapToVendorOrderDto(VendorOrder vo)
        {
            // ✅ Calculate shipping share based on percentage
            decimal shippingShare = 0;
            if (vo.Shipment?.Order != null && vo.Shipment.VendorOrders != null)
            {
                // جيب مجموع كل الـ items في الـ Order
                var orderSubTotal = vo.Shipment.VendorOrders
                    .SelectMany(v => v.Items)
                    .Sum(i => i.Total);

                // جيب مجموع الـ items بتاعة التاجر ده
                var vendorItemsSubTotal = vo.Items.Sum(i => i.Total);

                if (orderSubTotal > 0)
                {
                    var vendorPercentage = vendorItemsSubTotal / orderSubTotal;
                    shippingShare = vo.Shipment.Order.ShippingCost * vendorPercentage;
                }
            }

            return new VendorOrderDto
            {
                Id = vo.Id,
                VendorOrderBarcode = vo.VendorOrderBarcode,
                ShipmentId = vo.ShipmentId,
                VendorId = vo.VendorId,
                VendorName = vo.VendorName,
                VendorPhone = vo.VendorPhone,
                VendorAddress = vo.VendorAddress,
                DeliveryAgentId = vo.DeliveryAgentId,
                DeliveryAgentName = vo.DeliveryAgent?.FullName,
                DeliveryAgentPhone = vo.DeliveryAgent?.PhoneNumber,
                DeliveryType = vo.DeliveryType,
                Status = vo.Status,
                CreatedAt = vo.CreatedAt,
                PickedAt = vo.PickedAt,
                DeliveredAt = vo.DeliveredAt,
                TotalAmount = vo.Items.Sum(i => i.Total) + shippingShare, // ✅ النسبة
                Items = vo.Items.Select(i => new VendorOrderItemDto
                {
                    Id = i.Id,
                    ItemBarcode = i.ItemBarcode,
                    ProductId = i.ProductId,
                    ProductNameAr = i.ProductNameAr,
                    ProductNameEn = i.ProductNameEn,
                    ProductImage = i.ProductImage,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Total = i.Total
                }).ToList()
            };
        }

        #endregion
    }
}