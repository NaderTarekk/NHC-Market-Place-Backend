using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.Entities
{
    public class ChatMessage
    {
        public int Id { get; set; }

        public int SessionId { get; set; }
        public ChatSession Session { get; set; } = null!;

        public string? SenderId { get; set; }
        public ApplicationUser? Sender { get; set; }

        public string Content { get; set; } = string.Empty;
        public MessageSenderType SenderType { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
