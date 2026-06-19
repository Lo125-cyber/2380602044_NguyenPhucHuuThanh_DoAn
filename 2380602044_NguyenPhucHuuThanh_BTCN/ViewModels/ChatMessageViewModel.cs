namespace _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels
{
    public class ChatMessageViewModel
    {
        public string Sender { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        public bool IsBot { get; set; }
    }
}
