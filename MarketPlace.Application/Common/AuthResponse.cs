namespace MarketPlace.Application.Common
{
    // ✅ للـ Login/Register (بـ Token)
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public string? Role { get; set; }
        public UserDto? User { get; set; }
        public bool IsNewUser { get; set; }
    }

    // ✅ User DTO (للـ Response)
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
    }
}