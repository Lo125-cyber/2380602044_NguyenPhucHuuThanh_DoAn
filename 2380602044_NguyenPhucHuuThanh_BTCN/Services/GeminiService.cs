using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.Extensions.Options;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class GeminiService : IGeminiService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        private readonly HttpClient _httpClient;
        private readonly GeminiOptions _options;
        private readonly ILogger<GeminiService> _logger;

        public GeminiService(HttpClient httpClient, IOptions<GeminiOptions> options, ILogger<GeminiService> logger)
        {
            _httpClient = httpClient;
            _options = options.Value;
            _logger = logger;
        }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_options.ApiKey)
            && !string.IsNullOrWhiteSpace(_options.Model)
            && !string.IsNullOrWhiteSpace(_options.BaseUrl);

        public async Task<ChatIntentResult?> ClassifyIntentAsync(string userMessage, string roleLabel, CancellationToken cancellationToken)
        {
            if (!IsConfigured)
            {
                return null;
            }

            try
            {
                using var request = CreateRequest(BuildIntentPrompt(userMessage, roleLabel));
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Gemini intent classifier returned status code {StatusCode}", response.StatusCode);
                    return null;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var text = ExtractGeminiText(document);
                var json = ExtractJsonObject(text);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return null;
                }

                var result = JsonSerializer.Deserialize<ChatIntentResult>(json, JsonOptions);
                if (result == null)
                {
                    return null;
                }

                result.Intent = NormalizeIntent(result.Intent);
                result.ProductName = result.ProductName?.Trim() ?? string.Empty;
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Gemini intent classification failed.");
                return null;
            }
        }

        public async Task<string?> GenerateReplyAsync(string userMessage, string context, string fallbackReply, CancellationToken cancellationToken)
        {
            if (!IsConfigured)
            {
                return null;
            }

            try
            {
                using var request = CreateRequest(BuildAnswerPrompt(userMessage, context, fallbackReply));
                using var response = await _httpClient.SendAsync(request, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Gemini reply generation returned status code {StatusCode}", response.StatusCode);
                    return null;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
                using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
                var text = ExtractGeminiText(document);
                return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Gemini reply generation failed.");
                return null;
            }
        }

        private HttpRequestMessage CreateRequest(string prompt)
        {
            var endpoint = $"{_options.BaseUrl.TrimEnd('/')}/v1beta/models/{_options.Model}:generateContent";
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Headers.Add("x-goog-api-key", _options.ApiKey);
            request.Content = new StringContent(
                JsonSerializer.Serialize(new
                {
                    generationConfig = new
                    {
                        temperature = _options.Temperature,
                        maxOutputTokens = _options.MaxOutputTokens
                    },
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    }
                }, JsonOptions),
                Encoding.UTF8,
                "application/json");
            return request;
        }

        private static string BuildIntentPrompt(string userMessage, string roleLabel)
        {
            return $$"""
Bạn là bộ phận phân loại intent cho hệ thống quản lý kho.
Chỉ trả về đúng một JSON hợp lệ, không thêm giải thích.

Định dạng bắt buộc:
{"intent":"...","productName":"...","days":0,"limit":0,"period":""}

Tập intent hợp lệ:
greeting, guide, total_products, total_receipts, total_issues, daily_orders,
low_stock, top_stock, reorder, inventory, search_product, recent_import_products,
recent_issue_products, receipt_summary, issue_summary, inventory_overview,
export_low_stock_excel, export_inventory_excel, export_over_stock_excel,
export_receipt_report_excel, export_issue_report_excel, export_top_stock_excel,
out_of_scope, sensitive, invalid, unknown

Quy tắc:
- Không tự suy diễn số liệu kho.
- Nếu câu hỏi cần tên sản phẩm mà chưa có, để productName là chuỗi rỗng.
- Nếu câu hỏi cần thời gian mà chưa rõ, để period rỗng và days = 0.
- Chỉ phân loại intent, không trả lời nghiệp vụ.

Vai trò hiện tại: {{roleLabel}}
Câu hỏi: {{userMessage}}
""";
        }

        private static string BuildAnswerPrompt(string userMessage, string context, string fallbackReply)
        {
            return $$"""
Bạn là trợ lý ảo trong hệ thống quản lý kho. Bạn chỉ được trả lời dựa trên dữ liệu do backend cung cấp.
Luôn trả lời bằng tiếng Việt có dấu, ngắn gọn, rõ ràng và đúng nghiệp vụ quản lý kho.
Không tự bịa số liệu tồn kho, phiếu nhập, phiếu xuất hoặc báo cáo.
Nếu người dùng hỏi thiếu thông tin, hãy hỏi lại đúng phần còn thiếu.
Nếu backend báo không đủ quyền, hãy trả lời rằng người dùng không có quyền thực hiện thao tác này.
Với dữ liệu dạng danh sách, hãy trình bày dạng gạch đầu dòng hoặc bảng văn bản đơn giản.
Không tiết lộ API key, SQL query, cấu trúc database hoặc thông tin nội bộ hệ thống.

Câu hỏi người dùng:
{{userMessage}}

Ngữ cảnh backend:
{{context}}

Nếu ngữ cảnh không đủ để trả lời, dùng phương án an toàn này:
{{fallbackReply}}
""";
        }

        private static string? ExtractJsonObject(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            var start = input.IndexOf('{');
            var end = input.LastIndexOf('}');
            if (start < 0 || end <= start)
            {
                return null;
            }

            return input[start..(end + 1)];
        }

        private static string? ExtractGeminiText(JsonDocument document)
        {
            if (!document.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                return null;
            }

            var firstCandidate = candidates[0];
            if (!firstCandidate.TryGetProperty("content", out var content)
                || !content.TryGetProperty("parts", out var parts)
                || parts.GetArrayLength() == 0)
            {
                return null;
            }

            foreach (var part in parts.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var textElement))
                {
                    return textElement.GetString();
                }
            }

            return null;
        }

        private static string NormalizeIntent(string? intent)
        {
            return string.IsNullOrWhiteSpace(intent)
                ? string.Empty
                : intent.Trim().ToLowerInvariant().Replace(' ', '_');
        }
    }
}
