using Microsoft.AspNetCore.Http;

namespace MarketPlace.Domain.DTOs
{
    public class CreateBrandDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? Logo { get; set; }
    }

    public class UpdateBrandDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public string? Logo { get; set; }
        public bool? IsActive { get; set; }
    }

    public class BrandResponseDto
    {
        public int Id { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string? Logo { get; set; }
        public bool IsActive { get; set; }
        public int ProductCount { get; set; }
        public int ComplaintsCount { get; set; } 
        public bool IsBlocked { get; set; }
        public string? BlockReason { get; set; } 
        public int BlockCount { get; set; }
        public List<BlockHistoryDto> BlockHistory { get; set; } = new();
    }

    public class BlockHistoryDto
    {
        public int Id { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; } // ← الحظر الحالي
    }

    public class CreateBrandWithImageDto
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public IFormFile? Logo { get; set; }
    }

    public class UpdateBrandWithImageDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public IFormFile? Logo { get; set; }
        public bool RemoveLogo { get; set; } = false;
        public bool? IsActive { get; set; }
    }
}
