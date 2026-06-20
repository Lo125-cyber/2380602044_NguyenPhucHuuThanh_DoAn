using System.Text.Json;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Route("[controller]")]
    public class ChatController : Controller
    {
        private const string SessionKey = "WarehouseAiChatHistory";
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpGet("history")]
        public IActionResult History()
        {
            var history = GetHistory();
            return Json(history);
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] ChatMessageViewModel request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
            {
                return BadRequest(new { message = "Nội dung tin nhắn không được để trống." });
            }

            var history = GetHistory();
            var userMessage = new ChatMessageViewModel
            {
                Sender = string.IsNullOrWhiteSpace(User.Identity?.Name) ? "Bạn" : User.Identity!.Name!,
                Message = request.Message.Trim(),
                SentAt = DateTime.Now,
                IsBot = false
            };

            history.Add(userMessage);

            var botReply = await _chatService.GetBotReplyAsync(userMessage.Message, User, cancellationToken);
            history.Add(botReply);

            SaveHistory(history);

            return Json(new
            {
                userMessage,
                botMessage = botReply
            });
        }

        private List<ChatMessageViewModel> GetHistory()
        {
            var sessionData = HttpContext.Session.GetString(SessionKey);

            if (string.IsNullOrWhiteSpace(sessionData))
            {
                var welcomeMessages = _chatService.GetWelcomeMessages().ToList();
                SaveHistory(welcomeMessages);
                return welcomeMessages;
            }

            return JsonSerializer.Deserialize<List<ChatMessageViewModel>>(sessionData, JsonOptions)
                ?? _chatService.GetWelcomeMessages().ToList();
        }

        private void SaveHistory(List<ChatMessageViewModel> history)
        {
            HttpContext.Session.SetString(SessionKey, JsonSerializer.Serialize(history, JsonOptions));
        }
    }
}
