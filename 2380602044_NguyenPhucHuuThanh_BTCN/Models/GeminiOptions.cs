namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class GeminiOptions
    {
        public const string SectionName = "Gemini";

        public string ApiKey { get; set; } = string.Empty;

        public string Model { get; set; } = "gemini-3.5-flash";

        public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com";

        public int TimeoutSeconds { get; set; } = 30;

        public double Temperature { get; set; } = 0.2;

        public int MaxOutputTokens { get; set; } = 800;
    }
}
