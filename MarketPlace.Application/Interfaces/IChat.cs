using MarketPlace.Application.Common;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;

namespace MarketPlace.Application.Interfaces
{
    public interface IChat
    {
        Task<ApiResponse<ChatSessionDto>> StartSession(string userId, ChatType type);
        Task<ApiResponse<ChatMessageDto>> SendMessage(string userId, SendMessageDto dto);
        Task<ApiResponse<ChatMessageDto>> GetBotResponse(int sessionId, string userMessage);
        Task<ApiResponse<ChatSessionDto>> GetSession(int sessionId);
        Task<ApiResponse<List<ChatSessionDto>>> GetUserSessions(string userId);
        Task<ApiResponse<List<ChatSessionDto>>> GetWaitingSessions();
        Task<ApiResponse<ChatSessionDto>> JoinSession(string agentId, int sessionId);
        Task<ApiResponse<bool>> CloseSession(string userId, int sessionId);
        Task<ApiResponse<bool>> MarkAsRead(int sessionId, string userId);
    }

    public interface IBotService
    {
        string GetBotResponse(string message);
        List<BotFaqItem> GetFaqList();
    }

    public record BotFaqItem(string Question, string Keyword);
}
