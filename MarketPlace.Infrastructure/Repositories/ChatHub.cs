using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MarketPlace.Infrastructure.Repositories
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChat _chatRepo;
        private readonly IBotService _botService;

        public ChatHub(IChat chatRepo, IBotService botService)
        {
            _chatRepo = chatRepo;
            _botService = botService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst("uid")?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
            }
            await base.OnConnectedAsync();
        }

        public async Task JoinSession(int sessionId)
        {
            var roomName = $"session_{sessionId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
        }

        public async Task LeaveSession(int sessionId)
        {
            var roomName = $"session_{sessionId}";
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
        }

        public async Task SendMessage(int sessionId, string content)
        {
            var userId = Context.User?.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId)) return;

            var result = await _chatRepo.SendMessage(userId, new SendMessageDto
            {
                SessionId = sessionId,
                Content = content
            });

            if (!result.Success) return;

            var roomName = $"session_{sessionId}";
            var message = result.Data!;

            await Clients.Group(roomName).SendAsync("ReceiveMessage", new ChatHubMessage
            {
                SessionId = sessionId,
                MessageId = message.Id,
                Content = message.Content,
                SenderName = message.SenderName,
                SenderType = message.SenderType,
                CreatedAt = message.CreatedAt
            });

            var session = await _chatRepo.GetSession(sessionId);
            if (session.Data?.Type == ChatType.Bot)
            {
                await Task.Delay(500);

                var botResponse = _botService.GetBotResponse(content);

                await _chatRepo.GetBotResponse(sessionId, content);

                await Clients.Group(roomName).SendAsync("ReceiveMessage", new ChatHubMessage
                {
                    SessionId = sessionId,
                    MessageId = 0,
                    Content = botResponse,
                    SenderName = "المساعد الآلي",
                    SenderType = MessageSenderType.Bot,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        public async Task Typing(int sessionId)
        {
            var userId = Context.User?.FindFirst("uid")?.Value;
            var roomName = $"session_{sessionId}";
            await Clients.OthersInGroup(roomName).SendAsync("UserTyping", userId);
        }

        public async Task StopTyping(int sessionId)
        {
            var userId = Context.User?.FindFirst("uid")?.Value;
            var roomName = $"session_{sessionId}";
            await Clients.OthersInGroup(roomName).SendAsync("UserStoppedTyping", userId);
        }

        public async Task AgentJoinSession(int sessionId)
        {
            var agentId = Context.User?.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(agentId)) return;

            var result = await _chatRepo.JoinSession(agentId, sessionId);
            if (!result.Success) return;

            var roomName = $"session_{sessionId}";
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);

            await Clients.Group(roomName).SendAsync("AgentJoined", result.Data);
            await Clients.Group("support_agents").SendAsync("SessionTaken", sessionId);
        }

        public async Task JoinAgentsRoom()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "support_agents");

            var waitingSessions = await _chatRepo.GetWaitingSessions();
            await Clients.Caller.SendAsync("WaitingSessionsUpdate", waitingSessions.Data);
        }

        public async Task CloseSession(int sessionId)
        {
            var userId = Context.User?.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId)) return;

            var result = await _chatRepo.CloseSession(userId, sessionId);
            if (!result.Success) return;

            var roomName = $"session_{sessionId}";
            await Clients.Group(roomName).SendAsync("SessionClosed", sessionId);
        }

        public async Task MarkAsRead(int sessionId)
        {
            var userId = Context.User?.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userId)) return;

            await _chatRepo.MarkAsRead(sessionId, userId);

            var roomName = $"session_{sessionId}";
            await Clients.OthersInGroup(roomName).SendAsync("MessagesRead", sessionId, userId);
        }
    }

}
