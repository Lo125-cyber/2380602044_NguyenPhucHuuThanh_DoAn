using _2380602044_NguyenPhucHuuThanh_BTCN.Models;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IGeminiService
    {
        bool IsConfigured { get; }

        Task<ChatIntentResult?> ClassifyIntentAsync(string userMessage, string roleLabel, CancellationToken cancellationToken);

        Task<string?> GenerateReplyAsync(string userMessage, string context, string fallbackReply, CancellationToken cancellationToken);
    }
}
