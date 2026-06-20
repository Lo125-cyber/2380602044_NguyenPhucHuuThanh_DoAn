namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class GeminiOptions
    {
        public const string SectionName = "Gemini";

        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = "gemini-3.5-flash";

        public string Endpoint { get; set; } = "https://generativelanguage.googleapis.com/v1beta/models";
    }
}
