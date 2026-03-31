namespace MarketPlace.Domain.DTOs
{
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Role { get; set; }
        public int Age { get; set; }
        public string? BusinessName { get; set; }
        public string? CommercialRegistration { get; set; }
        public string? TaxNumber { get; set; }
        public string? BusinessAddress { get; set; }
        public bool IsApproved { get; set; } = false;
    }
}
