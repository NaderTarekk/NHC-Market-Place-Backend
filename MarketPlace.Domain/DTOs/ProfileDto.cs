namespace MarketPlace.Domain.DTOs
{
    public class ProfileDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; }
        public string? ProfileImage { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; }

        // Vendor fields
        public string? BusinessName { get; set; }
        public string? CommercialRegistration { get; set; }
        public string? TaxNumber { get; set; }
        public string? NationalId { get; set; }
        public string? BusinessAddress { get; set; }
        public bool IsApproved { get; set; }
    }

    public class ProfileStatsDto
    {
        public int OrdersCount { get; set; }
        public int WishlistCount { get; set; }
        public int ComplaintsCount { get; set; }
        public int ReviewsCount { get; set; }
    }

    public class UpdateProfileDto
    {
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImage { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Bio { get; set; }

        // Vendor fields
        public string? BusinessName { get; set; }
        public string? BusinessAddress { get; set; }
    }
}
