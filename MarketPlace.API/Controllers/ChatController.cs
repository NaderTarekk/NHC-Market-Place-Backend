using MarketPlace.Application.Interfaces;
using MarketPlace.Domain.DTOs;
using MarketPlace.Domain.Enums;
using MarketPlace.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace MarketPlace.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChat _chatRepo;
        private readonly IBotService _botService;
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatController(IChat chatRepo, IBotService botService, IHubContext<ChatHub> hubContext)
        {
            _chatRepo = chatRepo;
            _botService = botService;
            _hubContext = hubContext;
        }

        private string GetUserId() => User.FindFirst("uid")?.Value ?? "";

        [HttpPost("start")]
        public async Task<IActionResult> StartSession([FromBody] StartChatDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _chatRepo.StartSession(userId!, dto.Type);

            if (result.Success && dto.Type == ChatType.LiveSupport)
            {
                // ✅ ابعت notification للـ Agents
                var waitingSessions = await _chatRepo.GetWaitingSessions();
                await _hubContext.Clients.Group("support_agents").SendAsync("WaitingSessionsUpdate", waitingSessions.Data);
            }

            return Ok(result);
        }

        [HttpGet("session/{id}")]
        public async Task<IActionResult> GetSession(int id)
        {
            var result = await _chatRepo.GetSession(id);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("my-sessions")]
        public async Task<IActionResult> GetMySessions()
        {
            var userId = GetUserId();
            var result = await _chatRepo.GetUserSessions(userId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin,CustomerService")]
        [HttpGet("waiting")]
        public async Task<IActionResult> GetWaitingSessions()
        {
            var result = await _chatRepo.GetWaitingSessions();
            return Ok(result);
        }

        [Authorize(Roles = "Admin,CustomerService")]
        [HttpPost("join/{sessionId}")]
        public async Task<IActionResult> JoinSession(int sessionId)
        {
            var agentId = GetUserId();
            var result = await _chatRepo.JoinSession(agentId, sessionId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("close/{sessionId}")]
        public async Task<IActionResult> CloseSession(int sessionId)
        {
            var userId = GetUserId();
            var result = await _chatRepo.CloseSession(userId, sessionId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("faq")]
        public IActionResult GetFaq()
        {
            var faq = _botService.GetFaqList();
            return Ok(new { success = true, data = faq });
        }
    }
}
