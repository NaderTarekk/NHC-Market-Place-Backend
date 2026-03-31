using MarketPlace.Application.Common;
using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Entities;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarketPlace.Infrastructure.Repositories
{
    public class ChatRepo : IChat
    {
        private readonly MarketPlaceDbContext _context;
        private readonly IBotService _botService;

        public ChatRepo(MarketPlaceDbContext context, IBotService botService)
        {
            _context = context;
            _botService = botService;
        }

        public async Task<ApiResponse<ChatSessionDto>> StartSession(string userId, ChatType type)
        {
            var existingSession = await _context.ChatSessions
                .Include(s => s.Messages)
                .Include(s => s.Customer)
                .Include(s => s.Agent)
                .FirstOrDefaultAsync(s => s.CustomerId == userId
                    && s.Status != ChatStatus.Closed
                    && s.Type == type);

            if (existingSession != null)
            {
                return ApiResponse<ChatSessionDto>.SuccessResponse(MapToDto(existingSession), "لديك محادثة نشطة بالفعل");
            }

            var session = new ChatSession
            {
                SessionCode = GenerateSessionCode(),
                CustomerId = userId,
                Type = type,
                Status = type == ChatType.Bot ? ChatStatus.Active : ChatStatus.Waiting,
                CreatedAt = DateTime.UtcNow,
                LastMessageAt = DateTime.UtcNow
            };

            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync();

            var welcomeMessage = new ChatMessage
            {
                SessionId = session.Id,
                Content = type == ChatType.Bot
                    ? "مرحباً بك! 👋 أنا المساعد الآلي. كيف يمكنني مساعدتك اليوم?"
                    : "مرحباً بك! جاري تحويلك لأحد موظفي الدعم الفني...",
                SenderType = MessageSenderType.Bot,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(welcomeMessage);
            await _context.SaveChangesAsync();

            session = await _context.ChatSessions
                .Include(s => s.Messages)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == session.Id);

            return ApiResponse<ChatSessionDto>.SuccessResponse(MapToDto(session!), "تم إنشاء المحادثة بنجاح");
        }

        public async Task<ApiResponse<ChatMessageDto>> SendMessage(string userId, SendMessageDto dto)
        {
            var session = await _context.ChatSessions
                .Include(s => s.Customer)
                .Include(s => s.Agent)
                .FirstOrDefaultAsync(s => s.Id == dto.SessionId);

            if (session == null)
                return ApiResponse<ChatMessageDto>.FailureResponse("المحادثة غير موجودة");

            if (session.Status == ChatStatus.Closed)
                return ApiResponse<ChatMessageDto>.FailureResponse("المحادثة مغلقة");

            var senderType = MessageSenderType.Customer;
            if (!string.IsNullOrEmpty(userId))
            {
                senderType = userId == session.CustomerId
                    ? MessageSenderType.Customer
                    : MessageSenderType.Agent;
            }

            var message = new ChatMessage
            {
                SessionId = session.Id,
                SenderId = string.IsNullOrEmpty(userId) ? null : userId,
                Content = dto.Content,
                SenderType = senderType,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(message);
            session.LastMessageAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var user = string.IsNullOrEmpty(userId) ? null : await _context.Users.FindAsync(userId);
            var messageDto = new ChatMessageDto
            {
                Id = message.Id,
                SessionId = message.SessionId,
                SenderId = message.SenderId,
                SenderName = user?.FullName ?? "مستخدم",
                Content = message.Content,
                SenderType = message.SenderType,
                CreatedAt = message.CreatedAt
            };

            return ApiResponse<ChatMessageDto>.SuccessResponse(messageDto);
        }

        public async Task<ApiResponse<ChatMessageDto>> GetBotResponse(int sessionId, string userMessage)
        {
            var session = await _context.ChatSessions.FindAsync(sessionId);
            if (session == null || session.Type != ChatType.Bot)
                return ApiResponse<ChatMessageDto>.FailureResponse("المحادثة غير موجودة");

            var botResponse = _botService.GetBotResponse(userMessage);

            var message = new ChatMessage
            {
                SessionId = sessionId,
                Content = botResponse,
                SenderType = MessageSenderType.Bot,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(message);
            session.LastMessageAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<ChatMessageDto>.SuccessResponse(new ChatMessageDto
            {
                Id = message.Id,
                SessionId = message.SessionId,
                SenderName = "المساعد الآلي",
                Content = message.Content,
                SenderType = MessageSenderType.Bot,
                CreatedAt = message.CreatedAt
            });
        }

        public async Task<ApiResponse<ChatSessionDto>> GetSession(int sessionId)
        {
            var session = await _context.ChatSessions
                .Include(s => s.Messages.OrderBy(m => m.CreatedAt))
                .Include(s => s.Customer)
                .Include(s => s.Agent)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return ApiResponse<ChatSessionDto>.FailureResponse("المحادثة غير موجودة");

            return ApiResponse<ChatSessionDto>.SuccessResponse(MapToDto(session));
        }

        public async Task<ApiResponse<List<ChatSessionDto>>> GetUserSessions(string userId)
        {
            var sessions = await _context.ChatSessions
                .Include(s => s.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
                .Include(s => s.Customer)
                .Include(s => s.Agent)
                .Where(s => s.CustomerId == userId || s.AgentId == userId)
                .OrderByDescending(s => s.LastMessageAt)
                .ToListAsync();

            return ApiResponse<List<ChatSessionDto>>.SuccessResponse(sessions.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<List<ChatSessionDto>>> GetWaitingSessions()
        {
            var sessions = await _context.ChatSessions
                .Include(s => s.Messages.OrderByDescending(m => m.CreatedAt).Take(1))
                .Include(s => s.Customer)
                .Where(s => s.Status == ChatStatus.Waiting && s.Type == ChatType.LiveSupport)
                .OrderBy(s => s.CreatedAt)
                .ToListAsync();

            return ApiResponse<List<ChatSessionDto>>.SuccessResponse(sessions.Select(MapToDto).ToList());
        }

        public async Task<ApiResponse<ChatSessionDto>> JoinSession(string agentId, int sessionId)
        {
            var session = await _context.ChatSessions
                .Include(s => s.Messages)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session == null)
                return ApiResponse<ChatSessionDto>.FailureResponse("المحادثة غير موجودة");

            if (session.Status != ChatStatus.Waiting)
                return ApiResponse<ChatSessionDto>.FailureResponse("المحادثة غير متاحة للانضمام");

            var agent = await _context.Users.FindAsync(agentId);

            session.AgentId = agentId;
            session.Status = ChatStatus.Active;

            var joinMessage = new ChatMessage
            {
                SessionId = session.Id,
                Content = $"تم تحويلك إلى {agent?.FullName ?? "موظف الدعم"}. كيف يمكنني مساعدتك؟",
                SenderType = MessageSenderType.Agent,
                SenderId = agentId,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(joinMessage);
            session.LastMessageAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            session = await _context.ChatSessions
                .Include(s => s.Messages.OrderBy(m => m.CreatedAt))
                .Include(s => s.Customer)
                .Include(s => s.Agent)
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            return ApiResponse<ChatSessionDto>.SuccessResponse(MapToDto(session!), "تم الانضمام للمحادثة");
        }

        public async Task<ApiResponse<bool>> CloseSession(string userId, int sessionId)
        {
            var session = await _context.ChatSessions.FindAsync(sessionId);

            if (session == null)
                return ApiResponse<bool>.FailureResponse("المحادثة غير موجودة");

            if (session.CustomerId != userId && session.AgentId != userId)
                return ApiResponse<bool>.FailureResponse("غير مصرح لك بإغلاق هذه المحادثة");

            session.Status = ChatStatus.Closed;
            session.ClosedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponse<bool>.SuccessResponse(true, "تم إغلاق المحادثة");
        }

        public async Task<ApiResponse<bool>> MarkAsRead(int sessionId, string userId)
        {
            var messages = await _context.ChatMessages
                .Where(m => m.SessionId == sessionId && !m.IsRead && m.SenderId != userId)
                .ToListAsync();

            foreach (var msg in messages)
            {
                msg.IsRead = true;
            }

            await _context.SaveChangesAsync();
            return ApiResponse<bool>.SuccessResponse(true);
        }

        private static string GenerateSessionCode()
        {
            return $"CHAT-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        private static ChatSessionDto MapToDto(ChatSession session)
        {
            return new ChatSessionDto
            {
                Id = session.Id,
                SessionCode = session.SessionCode,
                CustomerName = session.Customer?.FullName ?? "عميل",
                AgentName = session.Agent?.FullName,
                Type = session.Type,
                Status = session.Status,
                CreatedAt = session.CreatedAt,
                LastMessageAt = session.LastMessageAt,
                Messages = session.Messages?.Select(m => new ChatMessageDto
                {
                    Id = m.Id,
                    SessionId = m.SessionId,
                    SenderId = m.SenderId,
                    SenderName = m.SenderType switch
                    {
                        MessageSenderType.Bot => "المساعد الآلي",
                        MessageSenderType.Agent => session.Agent?.FullName ?? "موظف الدعم",
                        _ => session.Customer?.FullName ?? "عميل"
                    },
                    Content = m.Content,
                    SenderType = m.SenderType,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt
                }).ToList() ?? new List<ChatMessageDto>()
            };
        }
    }

}
