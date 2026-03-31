namespace MarketPlace.Domain.DTOs
{
    public class TestimonialDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string? CustomerImage { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string CommentAr { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
