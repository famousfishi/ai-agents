using Microsoft.AspNetCore.Mvc;
using support_agent_api.Application.DTO;
using support_agent_api.Application.Interfaces;

namespace support_agent_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task SendMessage(ChatRequest request)
        {
            Response.ContentType = "text/plain; charset=utf-8";
            await _chatService.StreamReplyAsync(request, Response.Body);
        }
    }
}