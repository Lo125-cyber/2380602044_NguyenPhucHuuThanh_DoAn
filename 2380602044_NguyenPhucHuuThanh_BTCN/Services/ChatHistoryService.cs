using System.Text.Json;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class ChatHistoryService : IChatHistoryService
    {
        private const string SessionKey = "WarehouseAiChatHistory";
        private const int MaxMessagesToPersist = 40;
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public List<ChatMessageViewModel> GetHistory(ISession session, Func<IReadOnlyList<ChatMessageViewModel>> welcomeFactory)
        {
            var sessionData = session.GetString(SessionKey);
            if (string.IsNullOrWhiteSpace(sessionData))
            {
                var welcomeMessages = welcomeFactory().ToList();
                SaveHistory(session, welcomeMessages);
                return welcomeMessages;
            }

            return JsonSerializer.Deserialize<List<ChatMessageViewModel>>(sessionData, JsonOptions)
                ?? welcomeFactory().ToList();
        }

        public void SaveHistory(ISession session, List<ChatMessageViewModel> history)
        {
            var trimmedHistory = history.Count <= MaxMessagesToPersist
                ? history
                : history.Skip(history.Count - MaxMessagesToPersist).ToList();

            session.SetString(SessionKey, JsonSerializer.Serialize(trimmedHistory, JsonOptions));
        }
    }
}
