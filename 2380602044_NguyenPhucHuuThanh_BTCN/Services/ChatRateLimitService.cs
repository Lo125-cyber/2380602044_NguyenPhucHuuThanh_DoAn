using Microsoft.Extensions.Caching.Memory;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class ChatRateLimitService : IChatRateLimitService
    {
        private const double MinIntervalSeconds = 1.5;
        private const int DuplicateMessageBlockSeconds = 10;
        private const int MaxMessagesPerMinute = 20;
        private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

        private readonly IMemoryCache _memoryCache;

        public ChatRateLimitService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public Task<string?> ValidateAsync(HttpContext httpContext, string message, CancellationToken cancellationToken = default)
        {
            var key = BuildCacheKey(httpContext);
            var now = DateTimeOffset.UtcNow;
            var state = _memoryCache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CacheLifetime;
                return new RateLimitState();
            })!;

            lock (state.SyncRoot)
            {
                state.MessageTimestamps.RemoveAll(timestamp => (now - timestamp).TotalMinutes >= 1);

                if (state.LastMessageAt.HasValue && (now - state.LastMessageAt.Value).TotalSeconds < MinIntervalSeconds)
                {
                    return Task.FromResult<string?>("Bạn đang gửi tin nhắn quá nhanh. Vui lòng chờ thêm vài giây rồi thử lại.");
                }

                if (!string.IsNullOrWhiteSpace(state.LastMessageText)
                    && string.Equals(state.LastMessageText, message, StringComparison.OrdinalIgnoreCase)
                    && state.LastMessageAt.HasValue
                    && (now - state.LastMessageAt.Value).TotalSeconds < DuplicateMessageBlockSeconds)
                {
                    return Task.FromResult<string?>("Nội dung này vừa được gửi. Vui lòng đợi một chút hoặc thay đổi câu hỏi.");
                }

                if (state.MessageTimestamps.Count >= MaxMessagesPerMinute)
                {
                    return Task.FromResult<string?>("Bạn đã gửi quá nhiều tin nhắn trong 1 phút. Vui lòng thử lại sau.");
                }

                state.LastMessageAt = now;
                state.LastMessageText = message;
                state.MessageTimestamps.Add(now);
            }

            return Task.FromResult<string?>(null);
        }

        private static string BuildCacheKey(HttpContext httpContext)
        {
            var userId = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrWhiteSpace(userId))
            {
                return $"chat-rate-limit:user:{userId}";
            }

            return $"chat-rate-limit:session:{httpContext.Session.Id}";
        }

        private sealed class RateLimitState
        {
            public object SyncRoot { get; } = new();

            public DateTimeOffset? LastMessageAt { get; set; }

            public string LastMessageText { get; set; } = string.Empty;

            public List<DateTimeOffset> MessageTimestamps { get; } = [];
        }
    }
}
