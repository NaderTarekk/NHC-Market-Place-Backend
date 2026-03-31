using Microsoft.AspNetCore.Identity;

namespace MarketPlace.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // بيانات إضافية عندك في المشروع
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // لو هتستخدم Refresh Token (اختياري)
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        public string? Role { get; set; }
        public ICollection<UserAddress> Addresses { get; set; }

        public string? PasswordResetCode { get; set; }
        public DateTime? PasswordResetCodeExpiry { get; set; }

        // for vendors
        public string? BusinessName { get; set; }
        public string? CommercialRegistration { get; set; }
        public string? TaxNumber { get; set; }
        public string? NationalId { get; set; }
        public string? BusinessAddress { get; set; }
        public bool IsApproved { get; set; } = false;

        public string? ProfileImage { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Bio { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Banning
        public bool IsBanned { get; set; } = false;
        public string? BanReason { get; set; }
        public DateTime? BannedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }

        public decimal CommissionRate { get; set; } = 10.0m; // Default 10%
        public ICollection<Settlement> Settlements { get; set; } = new List<Settlement>();

        public string? CustomerQRCode { get; set; }

        // Provider (Local/Google) لو محتاجه
        //public string Provider { get; set; } = "Local";
    }
}
