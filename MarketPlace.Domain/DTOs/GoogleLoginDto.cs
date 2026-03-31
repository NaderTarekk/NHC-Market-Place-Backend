namespace MarketPlace.Domain.DTOs
{
    public class GoogleLoginDto
    {
        public string Token { get; set; }
    }

    public class CompleteGoogleProfileDto
    {
        public string Email { get; set; }
        public string GoogleToken { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
    }
}
