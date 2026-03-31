using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class WarehouseRepo : IWarehouse
    {
        private readonly MarketPlaceDbContext _context;

        public WarehouseRepo(MarketPlaceDbContext context)
        {
            _context = context;
        }

        // ===== SHELVES =====

        public async Task<ApiResponse<List<ShelfDto>>> GetAllShelves()
        {
            var shelves = await _context.TbShelves
                .Include(s => s.WarehouseOrders)
                .Where(s => s.IsActive)
                .OrderBy(s => s.Code)
                .Select(s => new ShelfDto
                {
                    Id = s.Id,
                    Code = s.Code,
                    QRCode = s.QRCode,
                    Description = s.Description,
                    IsActive = s.IsActive,
                    OrdersCount = s.WarehouseOrders.Count(wo => wo.Status == WarehouseOrderStatus.ReadyForPickup)
                })
                .ToListAsync();

            return ApiResponse<List<ShelfDto>>.SuccessResponse(shelves);
        }

        public async Task<ApiResponse<ShelfDto>> GetShelfById(int id)
        {
            var shelf = await _context.TbShelves
                .Include(s => s.WarehouseOrders)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shelf == null)
                return ApiResponse<ShelfDto>.FailureResponse("الرف غير موجود");

            var dto = new ShelfDto
            {
                Id = shelf.Id,
                Code = shelf.Code,
                QRCode = shelf.QRCode,
                Description = shelf.Description,
                IsActive = shelf.IsActive,
                OrdersCount = shelf.WarehouseOrders.Count(wo => wo.Status == WarehouseOrderStatus.ReadyForPickup)
            };

            return ApiResponse<ShelfDto>.SuccessResponse(dto);
        }

        public async Task<ApiResponse<ShelfDto>> CreateShelf(CreateShelfDto dto)
        {
            // Check if code exists
            if (await _context.TbShelves.AnyAsync(s => s.Code == dto.Code))
                return ApiResponse<ShelfDto>.FailureResponse("رقم الرف موجود بالفعل");

            var shelf = new Shelf
            {
                Code = dto.Code,
                Description = dto.Description,
                QRCode = $"SHELF-{dto.Code}-{Guid.NewGuid():N}",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.TbShelves.Add(shelf);
            await _context.SaveChangesAsync();

            var result = new ShelfDto
            {
                Id = shelf.Id,
                Code = shelf.Code,
                QRCode = shelf.QRCode,
                Description = shelf.Description,
                IsActive = shelf.IsActive,
                OrdersCount = 0
            };

            return ApiResponse<ShelfDto>.SuccessResponse(result, "تم إنشاء الرف بنجاح");
        }

        public async Task<ApiResponse> DeleteShelf(int id)
        {
            var shelf = await _context.TbShelves
                .Include(s => s.WarehouseOrders)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (shelf == null)
                return ApiResponse.FailureResponse("الرف غير موجود");

            if (shelf.WarehouseOrders.Any(wo => wo.Status == WarehouseOrderStatus.ReadyForPickup))
                return ApiResponse.FailureResponse("لا يمكن حذف رف يحتوي على طلبات");

            shelf.IsActive = false;
            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم حذف الرف");
        }

        // ===== WAREHOUSE ORDERS =====

        public async Task<ApiResponse<List<WarehouseOrderDto>>> GetWarehouseOrders()
        {
            var orders = await _context.TbWarehouseOrders
                .Include(wo => wo.Order)
                    .ThenInclude(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Vendor)
                .Include(wo => wo.Shelf)
                .OrderByDescending(wo => wo.CreatedAt)
                .Select(wo => new WarehouseOrderDto
                {
                    Id = wo.Id,
                    OrderId = wo.OrderId,
                    OrderNumber = wo.Order.OrderNumber,
                    VendorName = wo.Order.OrderItems.First().Product.Vendor!.UserName ?? "Unknown",
                    ShelfId = wo.ShelfId,
                    ShelfCode = wo.Shelf != null ? wo.Shelf.Code : null,
                    Status = wo.Status,
                    CreatedAt = wo.CreatedAt,
                    StoredAt = wo.StoredAt,
                    PickedAt = wo.PickedAt,
                    Notes = wo.Notes
                })
                .ToListAsync();

            return ApiResponse<List<WarehouseOrderDto>>.SuccessResponse(orders);
        }

        public async Task<ApiResponse<WarehouseOrderDto>> GetWarehouseOrderByQR(string qrCode)
        {
            var order = await _context.TbOrders
                .Include(o => o.WarehouseOrder)
                    .ThenInclude(wo => wo!.Shelf)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Vendor)
                .FirstOrDefaultAsync(o => o.OrderNumber == qrCode);

            if (order == null || order.WarehouseOrder == null)
                return ApiResponse<WarehouseOrderDto>.FailureResponse("الطلب غير موجود");

            var dto = new WarehouseOrderDto
            {
                Id = order.WarehouseOrder.Id,
                OrderId = order.Id,
                OrderNumber = order.OrderNumber,
                VendorName = order.OrderItems.First().Product.Vendor!.UserName ?? "Unknown",
                ShelfId = order.WarehouseOrder.ShelfId,
                ShelfCode = order.WarehouseOrder.Shelf?.Code,
                Status = order.WarehouseOrder.Status,
                CreatedAt = order.WarehouseOrder.CreatedAt,
                StoredAt = order.WarehouseOrder.StoredAt,
                PickedAt = order.WarehouseOrder.PickedAt,
                Notes = order.WarehouseOrder.Notes
            };

            return ApiResponse<WarehouseOrderDto>.SuccessResponse(dto);
        }

        public async Task<ApiResponse> StoreOrderInShelf(StoreOrderInShelfDto dto, string userId)
        {
            // Find order by QR
            var order = await _context.TbOrders
                .Include(o => o.WarehouseOrder)
                .FirstOrDefaultAsync(o => o.OrderNumber == dto.OrderQRCode);

            if (order == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            // Find shelf by QR
            var shelf = await _context.TbShelves
                .FirstOrDefaultAsync(s => s.QRCode == dto.ShelfQRCode);

            if (shelf == null)
                return ApiResponse.FailureResponse("الرف غير موجود");

            // Update or create warehouse order
            if (order.WarehouseOrder == null)
            {
                order.WarehouseOrder = new WarehouseOrder
                {
                    OrderId = order.Id,
                    CreatedAt = DateTime.UtcNow
                };
                _context.TbWarehouseOrders.Add(order.WarehouseOrder);
            }

            order.WarehouseOrder.ShelfId = shelf.Id;
            order.WarehouseOrder.Status = WarehouseOrderStatus.ReadyForPickup;
            order.WarehouseOrder.StoredAt = DateTime.UtcNow;
            order.WarehouseOrder.StoredById = userId;
            order.WarehouseOrder.Notes = dto.Notes;

            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse($"تم وضع الطلب في الرف {shelf.Code}");
        }

        public async Task<ApiResponse> MarkAsPickedUp(PickupOrderDto dto, string userId)
        {
            var order = await _context.TbOrders
                .Include(o => o.WarehouseOrder)
                .FirstOrDefaultAsync(o => o.OrderNumber == dto.OrderQRCode);

            if (order == null || order.WarehouseOrder == null)
                return ApiResponse.FailureResponse("الطلب غير موجود");

            if (order.WarehouseOrder.Status != WarehouseOrderStatus.ReadyForPickup)
                return ApiResponse.FailureResponse("الطلب غير جاهز للاستلام");

            order.WarehouseOrder.Status = WarehouseOrderStatus.PickedUp;
            order.WarehouseOrder.PickedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return ApiResponse.SuccessResponse("تم تسليم الطلب للعميل");
        }

        // ===== CUSTOMER ORDERS =====

        public async Task<ApiResponse<CustomerOrdersDto>> GetCustomerOrdersByQR(string customerQRCode)
        {
            var orders = await _context.TbOrders
                .Include(o => o.Customer)
                .Include(o => o.WarehouseOrder)
                    .ThenInclude(wo => wo!.Shelf)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                        .ThenInclude(p => p.Vendor)
                .Where(o => o.CustomerQRCode == customerQRCode)
                .ToListAsync();

            if (!orders.Any())
                return ApiResponse<CustomerOrdersDto>.FailureResponse("لا توجد طلبات لهذا العميل");

            var customer = orders.First().Customer;

            var dto = new CustomerOrdersDto
            {
                CustomerName = customer!.FullName,
                CustomerPhone = customer.PhoneNumber ?? "",
                CustomerQRCode = customerQRCode,
                Orders = orders.Select(o => new CustomerOrderItemDto
                {
                    OrderId = o.Id,
                    OrderNumber = o.OrderNumber,
                    OrderQRCode = o.OrderNumber,
                    VendorName = o.OrderItems.First().Product.Vendor!.UserName ?? "Unknown",
                    ShelfCode = o.WarehouseOrder?.Shelf?.Code,
                    Status = o.WarehouseOrder?.Status ?? WarehouseOrderStatus.Created,
                    Total = o.Total,
                    CreatedAt = o.CreatedAt
                }).ToList()
            };

            return ApiResponse<CustomerOrdersDto>.SuccessResponse(dto);
        }

        // ===== SEARCH =====

        public async Task<ApiResponse<List<WarehouseOrderDto>>> SearchWarehouse(SearchWarehouseDto dto)
        {
            var query = _context.TbWarehouseOrders
                .Include(wo => wo.Order)
                    .ThenInclude(o => o.Customer)
                .Include(wo => wo.Order)
                    .ThenInclude(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Vendor)
                .Include(wo => wo.Shelf)
                .AsQueryable();

            if (!string.IsNullOrEmpty(dto.OrderNumber))
            {
                query = query.Where(wo => wo.Order.OrderNumber.Contains(dto.OrderNumber));
            }

            if (!string.IsNullOrEmpty(dto.PhoneNumber))
            {
                query = query.Where(wo => wo.Order.Customer!.PhoneNumber!.Contains(dto.PhoneNumber));
            }

            if (!string.IsNullOrEmpty(dto.QRCode))
            {
                query = query.Where(wo => wo.Order.OrderNumber == dto.QRCode ||
                                         wo.Order.CustomerQRCode == dto.QRCode);
            }

            var results = await query
                .Select(wo => new WarehouseOrderDto
                {
                    Id = wo.Id,
                    OrderId = wo.OrderId,
                    OrderNumber = wo.Order.OrderNumber,
                    VendorName = wo.Order.OrderItems.First().Product.Vendor!.UserName ?? "Unknown",
                    ShelfId = wo.ShelfId,
                    ShelfCode = wo.Shelf != null ? wo.Shelf.Code : null,
                    Status = wo.Status,
                    CreatedAt = wo.CreatedAt,
                    StoredAt = wo.StoredAt,
                    PickedAt = wo.PickedAt,
                    Notes = wo.Notes
                })
                .ToListAsync();

            return ApiResponse<List<WarehouseOrderDto>>.SuccessResponse(results);
        }
    }
}