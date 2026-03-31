using MarketPlace.Domain.Enums;

namespace MarketPlace.Domain.DTOs
{
    public class StartChatDto
    {
        public ChatType Type { get; set; }
    }

    public class SendMessageDto
    {
        public int SessionId { get; set; }
        public string Content { get; set; } = string.Empty;
    }

    public class ChatSessionDto
    {
        public int Id { get; set; }
        public string SessionCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string? AgentName { get; set; }
        public ChatType Type { get; set; }
        public ChatStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastMessageAt { get; set; }
        public List<ChatMessageDto> Messages { get; set; } = new();
    }

    public class ChatMessageDto
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public string? SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public MessageSenderType SenderType { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChatHubMessage
    {
        public int SessionId { get; set; }
        public string SessionCode { get; set; } = string.Empty;
        public int MessageId { get; set; }
        public string Content { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public MessageSenderType SenderType { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
