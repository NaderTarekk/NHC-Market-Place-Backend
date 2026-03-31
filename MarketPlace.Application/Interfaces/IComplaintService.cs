using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;

namespace MarketPlace.Application.Interfaces
{
    public interface IComplaintService
    {
        Task<ComplaintResponseDto> CreateComplaintAsync(string customerId, CreateComplaintDto dto);
        Task<IEnumerable<ComplaintResponseDto>> GetCustomerComplaintsAsync(string customerId);
        Task<IEnumerable<ComplaintResponseDto>> GetAllComplaintsAsync();
        Task<ComplaintResponseDto> GetComplaintByIdAsync(int id);
        Task<bool> UpdateComplaintStatusAsync(int id, UpdateComplaintStatusDto dto);
        Task<bool> DeleteComplaintAsync(int id);

        // Brand Blocking
        Task<bool> BlockBrandAsync(BlockBrandDto dto, string adminId);
        Task<bool> UnblockBrandAsync(int brandId);
        Task<bool> IsBrandBlockedAsync(int brandId);
        Task<IEnumerable<BrandBlock>> GetBlockedBrandsAsync();
    }
}
