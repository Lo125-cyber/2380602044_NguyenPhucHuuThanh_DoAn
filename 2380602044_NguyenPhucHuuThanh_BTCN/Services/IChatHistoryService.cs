using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IChatHistoryService
    {
        List<ChatMessageViewModel> GetHistory(ISession session, Func<IReadOnlyList<ChatMessageViewModel>> welcomeFactory);

        void SaveHistory(ISession session, List<ChatMessageViewModel> history);
    }
}
