using BrokerMetrics.Gpt.Api.Db;
using BrokerMetrics.Gpt.Api.Models;
using BrokerMetrics.Gpt.Api.Services;
using LoneWolf.Common.Authentication.Token.Attributes;
using LoneWolf.Common.Authentication.Token.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace BrokerMetrics.Gpt.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [LwtAuthorize]
    public class ChatController : ControllerBase
    {
        private readonly ILogger<ChatController> _logger;
        private readonly ChatService _chatService;
        private readonly ILwtTokenService _tokenService;

        public ChatController(ILogger<ChatController> logger, ChatService chatService, ILwtTokenService tokenService)
        {
            _logger = logger; 
            _chatService = chatService;
            _tokenService = tokenService;
        }

        [HttpPost]
        public async Task<IEnumerable<ChatMessageContent>> Chat([FromBody] string userMessage)
        {
            return await _chatService.Chat(userMessage, _tokenService.JwtPayload.LwtClaim.UserId);
        }

    }
}
