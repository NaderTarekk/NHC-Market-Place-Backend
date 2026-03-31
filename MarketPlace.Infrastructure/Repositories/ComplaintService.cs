using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Infrastructure.Repositories
{
    public class ComplaintService : IComplaintService
    {
        private readonly MarketPlaceDbContext _context;

        public ComplaintService(MarketPlaceDbContext context)
        {
            _context = context;
        }

        public async Task<ComplaintResponseDto> CreateComplaintAsync(string customerId, CreateComplaintDto dto)
        {
            var complaint = new Complaint
            {
                CustomerId = customerId,
                Title = dto.Title,
                Description = dto.Description,
                ProductId = dto.ProductId,
                BrandId = dto.BrandId,
                SellerId = dto.SellerId,
                Type = (ComplaintType)dto.Type,
                Status = ComplaintStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            _context.TbComplaints.Add(complaint);
            await _context.SaveChangesAsync();

            return await GetComplaintByIdAsync(complaint.Id);
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetCustomerComplaintsAsync(string customerId)
        {
            var complaints = await _context.TbComplaints
                .Where(c => c.CustomerId == customerId)  // ✅ تأكد إن الـ customerId صح
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ComplaintResponseDto
                {
                    Id = c.Id,
                    CustomerId = c.CustomerId,
                    Title = c.Title,
                    Description = c.Description,
                    ProductId = c.ProductId,
                    ProductName = c.Product != null ? (c.Product.NameAr ?? c.Product.NameEn) : null,
                    BrandId = c.BrandId,
                    BrandName = c.Brand != null ? (c.Brand.NameAr ?? c.Brand.NameEn) : null,
                    SellerId = c.SellerId,
                    SellerName = c.Seller != null ? (c.Seller.FullName ?? c.Seller.BusinessName) : null,
                    Type = c.Type.ToString(),
                    Status = c.Status.ToString(),
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    AdminResponse = c.AdminResponse,
                    ResponsedAt = c.ResponsedAt
                })
                .ToListAsync();

            return complaints;  // ✅ لو مفيش شكاوي هترجع empty array
        }

        public async Task<IEnumerable<ComplaintResponseDto>> GetAllComplaintsAsync()
        {
            return await _context.TbComplaints
                .Include(c => c.Customer)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new ComplaintResponseDto
                {
                    Id = c.Id,
                    CustomerId = c.CustomerId,
                    CustomerName = c.Customer != null ? c.Customer.FullName : null,
                    Title = c.Title,
                    Description = c.Description,
                    ProductId = c.ProductId,
                    ProductName = c.Product != null ? (c.Product.NameAr ?? c.Product.NameEn) : null,
                    BrandId = c.BrandId,
                    BrandName = c.Brand != null ? (c.Brand.NameAr ?? c.Brand.NameEn) : null,
                    SellerId = c.SellerId,
                    SellerName = c.Seller != null ? (c.Seller.FullName ?? c.Seller.BusinessName) : null,
                    Type = c.Type.ToString(),
                    Status = c.Status.ToString(),
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    AdminResponse = c.AdminResponse,
                    ResponsedAt = c.ResponsedAt
                })
                .ToListAsync();
        }

        // ✅ لازم تكون static
        private static ComplaintResponseDto MapToDto(Complaint complaint)
        {
            return new ComplaintResponseDto
            {
                Id = complaint.Id,
                CustomerId = complaint.CustomerId,
                Title = complaint.Title,
                Description = complaint.Description,
                ProductId = complaint.ProductId,
                ProductName = complaint.Product?.NameAr ?? complaint.Product?.NameEn,
                BrandId = complaint.BrandId,
                BrandName = complaint.Brand?.NameAr ?? complaint.Brand?.NameEn,
                SellerId = complaint.SellerId,
                SellerName = complaint.Seller?.FullName ?? complaint.Seller?.BusinessName,
                Type = complaint.Type.ToString(),
                Status = complaint.Status.ToString(),
                CreatedAt = complaint.CreatedAt,
                UpdatedAt = complaint.UpdatedAt,
                AdminResponse = complaint.AdminResponse,
                ResponsedAt = complaint.ResponsedAt
            };
        }

        public async Task<ComplaintResponseDto> GetComplaintByIdAsync(int id)
        {
            var complaint = await _context.TbComplaints
                .Include(c => c.Product)
                .Include(c => c.Brand)
                .Include(c => c.Seller)
                .FirstOrDefaultAsync(c => c.Id == id);

            return complaint != null ? MapToDto(complaint) : null;
        }

        public async Task<bool> UpdateComplaintStatusAsync(int id, UpdateComplaintStatusDto dto)
        {
            var complaint = await _context.TbComplaints.FindAsync(id);
            if (complaint == null) return false;

            complaint.Status = (ComplaintStatus)dto.Status;
            complaint.AdminResponse = dto.AdminResponse;
            complaint.UpdatedAt = DateTime.UtcNow;
            complaint.ResponsedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteComplaintAsync(int id)
        {
            var complaint = await _context.TbComplaints.FindAsync(id);
            if (complaint == null) return false;

            _context.TbComplaints.Remove(complaint);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> BlockBrandAsync(BlockBrandDto dto, string adminId)
        {
            var existingBlock = await _context.TbBrandBlocks
                .FirstOrDefaultAsync(b => b.BrandId == dto.BrandId && b.IsActive);

            if (existingBlock != null)
                return false;

            var block = new BrandBlock
            {
                BrandId = dto.BrandId,
                Reason = dto.Reason,
                AdminId = adminId,
                BlockedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.TbBrandBlocks.Add(block);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnblockBrandAsync(int brandId)
        {
            var block = await _context.TbBrandBlocks
                .FirstOrDefaultAsync(b => b.BrandId == brandId && b.IsActive);

            if (block == null) return false;

            block.IsActive = false;
            block.UnblockedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsBrandBlockedAsync(int brandId)
        {
            return await _context.TbBrandBlocks
                .AnyAsync(b => b.BrandId == brandId && b.IsActive);
        }

        public async Task<IEnumerable<BrandBlock>> GetBlockedBrandsAsync()
        {
            return await _context.TbBrandBlocks
                .Where(b => b.IsActive)
                .Include(b => b.Brand)
                .OrderByDescending(b => b.BlockedAt)
                .ToListAsync();
        }
    }
}