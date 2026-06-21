using System.Net;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Route("[controller]")]
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        private readonly IChatHistoryService _chatHistoryService;
        private readonly IChatRateLimitService _chatRateLimitService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(
            IChatService chatService,
            IChatHistoryService chatHistoryService,
            IChatRateLimitService chatRateLimitService,
            ILogger<ChatController> logger)
        {
            _chatService = chatService;
            _chatHistoryService = chatHistoryService;
            _chatRateLimitService = chatRateLimitService;
            _logger = logger;
        }

        [HttpGet("history")]
        public IActionResult History()
        {
            var history = _chatHistoryService.GetHistory(HttpContext.Session, _chatService.GetWelcomeMessages);
            return Json(history);
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] ChatSendRequestViewModel request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
            {
                return BadRequest(new { message = "Nội dung tin nhắn không được để trống." });
            }

            var trimmedMessage = request.Message.Trim();
            var spamError = await _chatRateLimitService.ValidateAsync(HttpContext, trimmedMessage, cancellationToken);
            if (spamError != null)
            {
                return StatusCode(StatusCodes.Status429TooManyRequests, new { message = spamError });
            }

            var history = _chatHistoryService.GetHistory(HttpContext.Session, _chatService.GetWelcomeMessages);
            var userMessage = new ChatMessageViewModel
            {
                Sender = string.IsNullOrWhiteSpace(User.Identity?.Name) ? "Ban" : User.Identity!.Name!,
                Message = trimmedMessage,
                SentAt = DateTime.Now,
                IsBot = false
            };

            history.Add(userMessage);

            try
            {
                var botReply = await _chatService.GetBotReplyAsync(userMessage.Message, User, cancellationToken);
                history.Add(botReply);
                _chatHistoryService.SaveHistory(HttpContext.Session, history);

                return Json(new
                {
                    userMessage,
                    botMessage = botReply
                });
            }
            catch (ChatRequestException ex)
            {
                return StatusCode((int)ex.StatusCode, new { message = ex.Message });
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return StatusCode((int)HttpStatusCode.RequestTimeout, new { message = "Yêu cầu đã bị hủy." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected chatbox error.");
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "Chatbox tạm thời không phản hồi. Vui lòng thử lại sau ít phút."
                });
            }
        }
    }
}
