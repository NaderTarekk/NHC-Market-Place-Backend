using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.Entities
{
    public class ChatSession
    {
        public int Id { get; set; }
        public string SessionCode { get; set; } = string.Empty;

        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        public string? AgentId { get; set; }
        public ApplicationUser? Agent { get; set; }

        public ChatType Type { get; set; } = ChatType.Bot;
        public ChatStatus Status { get; set; } = ChatStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedAt { get; set; }
        public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;

        public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
    }

}
