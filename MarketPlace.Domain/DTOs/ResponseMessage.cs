using MarketPlace.Domain.Entities;

namespace MarketPlace.Domain.DTOs
{
    public class ResponseMessage
    {
        public bool success { get; set; }
        public string message { get; set; }
        public bool isNewUser { get; set; } 
        public string? refreshToken { get; set; }
        public string? token { get; set; }
        public string? role { get; set; }
        public ApplicationUser? user { get; set; }
    }
}
