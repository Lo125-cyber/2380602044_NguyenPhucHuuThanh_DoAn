using System.Security.Claims;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IChatService
    {
        IReadOnlyList<ChatMessageViewModel> GetWelcomeMessages();

        Task<ChatMessageViewModel> GetBotReplyAsync(string message, ClaimsPrincipal? user, CancellationToken cancellationToken = default);
    }
}
