using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public class ChatService : IChatService
    {
        private const string OutOfScopeReply = "Tôi chỉ hỗ trợ các chức năng liên quan đến hệ thống quản lý kho hàng.";
        private const string InvalidReply = "Yêu cầu không hợp lệ hoặc không được phép.";
        private const string SensitiveReply = "Tôi không thể cung cấp thông tin hoặc thực hiện yêu cầu này.";

        private readonly IInventoryQueryService _inventoryQueryService;
        private readonly IReportExportService _reportExportService;
        private readonly IGeminiService _geminiService;
        private readonly IPermissionService _permissionService;
        private readonly ILogger<ChatService> _logger;

        public ChatService(
            IInventoryQueryService inventoryQueryService,
            IReportExportService reportExportService,
            IGeminiService geminiService,
            IPermissionService permissionService,
            ILogger<ChatService> logger)
        {
            _inventoryQueryService = inventoryQueryService;
            _reportExportService = reportExportService;
            _geminiService = geminiService;
            _permissionService = permissionService;
            _logger = logger;
        }

        public IReadOnlyList<ChatMessageViewModel> GetWelcomeMessages()
        {
            var now = DateTime.Now;
            return
            [
                new ChatMessageViewModel
                {
                    Sender = "Trợ lý kho AI",
                    Message = "Xin chào, tôi hỗ trợ tra cứu tồn kho, sản phẩm, phiếu nhập, phiếu xuất và hướng dẫn sử dụng hệ thống.",
                    SentAt = now,
                    IsBot = true
                },
                new ChatMessageViewModel
                {
                    Sender = "Trợ lý kho AI",
                    Message = "Bạn có thể hỏi như: \"Kiểm tra tồn kho sản phẩm ABC\", \"Sản phẩm nào sắp hết hàng?\", \"Tháng này có bao nhiêu phiếu nhập?\"",
                    SentAt = now.AddSeconds(1),
                    IsBot = true
                }
            ];
        }

        public async Task<ChatMessageViewModel> GetBotReplyAsync(string message, ClaimsPrincipal? user, CancellationToken cancellationToken = default)
        {
            var normalizedMessage = NormalizeText(message);
            var reply = await ResolveReplyAsync(message, normalizedMessage, user, cancellationToken);

            return new ChatMessageViewModel
            {
                Sender = "Trợ lý kho AI",
                Message = reply.Message,
                DownloadUrl = reply.DownloadUrl,
                DownloadFileName = reply.DownloadFileName,
                SentAt = DateTime.Now,
                IsBot = true
            };
        }

        private async Task<ChatReply> ResolveReplyAsync(
            string originalMessage,
            string normalizedMessage,
            ClaimsPrincipal? user,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(normalizedMessage))
            {
                return ChatReply.Text("Bạn hãy nhập câu hỏi cụ thể về quản lý kho để tôi hỗ trợ chính xác hơn.");
            }

            var intent = DetectIntentFromRules(originalMessage, normalizedMessage)
                ?? await _geminiService.ClassifyIntentAsync(originalMessage, _permissionService.GetRoleLabel(user), cancellationToken)
                ?? new ChatIntentResult { Intent = "unknown" };

            switch (NormalizeIntent(intent.Intent))
            {
                case "sensitive":
                    return ChatReply.Text(SensitiveReply);
                case "invalid":
                    return ChatReply.Text(InvalidReply);
                case "out_of_scope":
                    return ChatReply.Text(OutOfScopeReply);
                case "greeting":
                    return ChatReply.Text("Xin chào. Tôi có thể hỗ trợ tra cứu tồn kho, sản phẩm, phiếu nhập, phiếu xuất và xuất báo cáo Excel.");
                case "guide":
                    return ChatReply.Text(GetSystemGuide());
                case "total_products":
                    _permissionService.EnsurePermission(user, "inventory.view");
                    return ChatReply.Text(await GetTotalProductsSummaryAsync(cancellationToken));
                case "total_receipts":
                    _permissionService.EnsurePermission(user, "slip.view");
                    return ChatReply.Text(await GetTotalReceiptsSummaryAsync(cancellationToken));
                case "total_issues":
                    _permissionService.EnsurePermission(user, "slip.view");
                    return ChatReply.Text(await GetTotalIssuesSummaryAsync(cancellationToken));
                case "daily_orders":
                    _permissionService.EnsurePermission(user, "slip.view");
                    return ChatReply.Text(await GetDailyOrderSummaryAsync(cancellationToken));
                case "low_stock":
                    _permissionService.EnsurePermission(user, "inventory.view_low_stock");
                    return ChatReply.Text(await GetLowStockSummaryAsync(cancellationToken));
                case "top_stock":
                    _permissionService.EnsurePermission(user, "inventory.view");
                    return ChatReply.Text(await GetTopStockProductsAsync(intent.Limit, cancellationToken));
                case "reorder":
                    _permissionService.EnsurePermission(user, "inventory.view_low_stock");
                    return ChatReply.Text(await GetReorderSuggestionsAsync(cancellationToken));
                case "inventory":
                    _permissionService.EnsurePermission(user, "inventory.view");
                    return ChatReply.Text(await GetInventoryAnswerAsync(intent.ProductName, cancellationToken));
                case "search_product":
                    _permissionService.EnsurePermission(user, "inventory.view");
                    return ChatReply.Text(await SearchProductsAsync(intent.ProductName, cancellationToken));
                case "inventory_overview":
                    _permissionService.EnsurePermission(user, "inventory.view");
                    return ChatReply.Text(await GetInventoryOverviewAsync(cancellationToken));
                case "recent_import_products":
                    _permissionService.EnsurePermission(user, "slip.view");
                    return ChatReply.Text(await GetRecentImportedProductsAsync(intent.Days, cancellationToken));
                case "recent_issue_products":
                    _permissionService.EnsurePermission(user, "slip.view");
                    return ChatReply.Text(await GetRecentIssuedProductsAsync(intent.Days, cancellationToken));
                case "receipt_summary":
                    _permissionService.EnsurePermission(user, "slip.view");
                    if (NeedsDateRange(originalMessage, intent))
                    {
                        return ChatReply.Text("Bạn muốn thống kê phiếu nhập trong khoảng thời gian nào? Ví dụ: hôm nay, 7 ngày, 30 ngày.");
                    }

                    return ChatReply.Text(await GetReceiptSummaryAsync(ResolveReportFromDate(intent), ResolveReportToDate(intent), cancellationToken));
                case "issue_summary":
                    _permissionService.EnsurePermission(user, "slip.view");
                    if (NeedsDateRange(originalMessage, intent))
                    {
                        return ChatReply.Text("Bạn muốn thống kê phiếu xuất trong khoảng thời gian nào? Ví dụ: hôm nay, 7 ngày, 30 ngày.");
                    }

                    return ChatReply.Text(await GetIssueSummaryAsync(ResolveReportFromDate(intent), ResolveReportToDate(intent), cancellationToken));
                case "export_help":
                    _permissionService.EnsurePermission(user, "report.export");
                    return ChatReply.Text(GetExportExcelGuide());
                case "export_inventory_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    return ChatReply.FromReport(await _reportExportService.ExportInventoryAsync(cancellationToken));
                case "export_low_stock_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    return ChatReply.FromReport(await _reportExportService.ExportLowStockAsync(cancellationToken));
                case "export_over_stock_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    return ChatReply.FromReport(await _reportExportService.ExportOverStockAsync(cancellationToken));
                case "export_top_stock_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    return ChatReply.FromReport(await _reportExportService.ExportTopStockAsync(NormalizeLimit(intent.Limit, 10), cancellationToken));
                case "export_receipt_report_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    if (NeedsDateRange(originalMessage, intent))
                    {
                        return ChatReply.Text("Bạn muốn xuất báo cáo phiếu nhập theo khoảng thời gian nào?");
                    }

                    return ChatReply.FromReport(await _reportExportService.ExportReceiptReportAsync(
                        ResolveReportFromDate(intent),
                        ResolveReportToDate(intent),
                        cancellationToken));
                case "export_issue_report_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    if (NeedsDateRange(originalMessage, intent))
                    {
                        return ChatReply.Text("Bạn muốn xuất báo cáo phiếu xuất theo khoảng thời gian nào?");
                    }

                    return ChatReply.FromReport(await _reportExportService.ExportIssueReportAsync(
                        ResolveReportFromDate(intent),
                        ResolveReportToDate(intent),
                        cancellationToken));
                case "export_stock_discrepancy_excel":
                    _permissionService.EnsurePermission(user, "report.export");
                    return ChatReply.FromReport(await _reportExportService.ExportStockDiscrepancyReportAsync(cancellationToken));
                case "stock_adjustment_approval_request":
                    return ChatReply.Text("Tôi không được phép tự động duyệt hoặc từ chối phiếu điều chỉnh kho. Tôi chỉ có thể tra cứu, gợi ý thao tác hoặc hướng dẫn bạn vào màn hình chi tiết để tự xác nhận.");
                default:
                    return ChatReply.Text(await GetFallbackOrGeminiReplyAsync(originalMessage, user, intent, cancellationToken));
            }
        }

        private ChatIntentResult? DetectIntentFromRules(string originalMessage, string normalizedMessage)
        {
            var result = new ChatIntentResult
            {
                Intent = "unknown",
                ProductName = ExtractProductKeyword(originalMessage, normalizedMessage),
                Days = ExtractDays(normalizedMessage),
                Limit = ExtractLimit(normalizedMessage),
                Period = ExtractPeriod(normalizedMessage)
            };

            if (ContainsAny(normalizedMessage, "xin chao", "chao", "hello", "hi"))
            {
                result.Intent = "greeting";
                return result;
            }

            if (ContainsAny(normalizedMessage, "huong dan", "cach dung", "tro giup"))
            {
                result.Intent = "guide";
                return result;
            }

            if (ContainsAny(normalizedMessage, "xuat", "excel", "bao cao", "tai file", "tao file", "lap file"))
            {
                if (ContainsAny(normalizedMessage, "chenh lech kho", "kiem ke chenhlech", "dieu chinh ton"))
                {
                    result.Intent = "export_stock_discrepancy_excel";
                    return result;
                }

                if (ContainsAny(normalizedMessage, "sap het", "duoi han muc", "thieu hang"))
                {
                    result.Intent = "export_low_stock_excel";
                    return result;
                }

                if (ContainsAny(normalizedMessage, "vuot ton", "toi da"))
                {
                    result.Intent = "export_over_stock_excel";
                    return result;
                }

                if (ContainsAny(normalizedMessage, "top ton", "nhieu nhat"))
                {
                    result.Intent = "export_top_stock_excel";
                    return result;
                }

                if (ContainsAny(normalizedMessage, "nhap hang", "phieu nhap"))
                {
                    result.Intent = "export_receipt_report_excel";
                    return result;
                }

                if (ContainsAny(normalizedMessage, "xuat hang", "phieu xuat"))
                {
                    result.Intent = "export_issue_report_excel";
                    return result;
                }

                if (ContainsAny(normalizedMessage, "ton kho", "bao cao ton", "danh sach ton"))
                {
                    result.Intent = "export_inventory_excel";
                    return result;
                }

                result.Intent = "export_help";
                return result;
            }

            if (ContainsAny(normalizedMessage, "duyet dieu chinh", "phe duyet dieu chinh", "tu choi dieu chinh", "duyet phieu dieu chinh"))
            {
                result.Intent = "stock_adjustment_approval_request";
                return result;
            }

            if (ContainsAny(normalizedMessage, "top ton", "nhieu nhat"))
            {
                result.Intent = "top_stock";
                return result;
            }

            if (ContainsAny(normalizedMessage, "sap het", "duoi han muc", "thieu hang"))
            {
                result.Intent = "low_stock";
                return result;
            }

            if (ContainsAny(normalizedMessage, "de xuat nhap", "can nhap them", "goi y nhap"))
            {
                result.Intent = "reorder";
                return result;
            }

            if (ContainsAny(normalizedMessage, "tong san pham", "bao nhieu san pham"))
            {
                result.Intent = "total_products";
                return result;
            }

            if (ContainsAny(normalizedMessage, "tong phieu nhap"))
            {
                result.Intent = "total_receipts";
                return result;
            }

            if (ContainsAny(normalizedMessage, "tong phieu xuat"))
            {
                result.Intent = "total_issues";
                return result;
            }

            if (ContainsAny(normalizedMessage, "hom nay", "trong ngay") && ContainsAny(normalizedMessage, "phieu nhap", "phieu xuat", "don hang"))
            {
                result.Intent = "daily_orders";
                return result;
            }

            if (ContainsAny(normalizedMessage, "nhap trong", "nhap gan day", "san pham nhap"))
            {
                result.Intent = "recent_import_products";
                return result;
            }

            if (ContainsAny(normalizedMessage, "xuat trong", "xuat gan day", "san pham xuat"))
            {
                result.Intent = "recent_issue_products";
                return result;
            }

            if (ContainsAny(normalizedMessage, "tong hop nhap", "thong ke nhap", "bao cao nhap"))
            {
                result.Intent = "receipt_summary";
                return result;
            }

            if (ContainsAny(normalizedMessage, "tong hop xuat", "thong ke xuat", "bao cao xuat"))
            {
                result.Intent = "issue_summary";
                return result;
            }

            if (ContainsAny(normalizedMessage, "ton kho", "con bao nhieu", "so luong ton"))
            {
                result.Intent = string.IsNullOrWhiteSpace(result.ProductName) ? "inventory_overview" : "inventory";
                return result;
            }

            if (ContainsAny(normalizedMessage, "tim san pham", "tra cuu san pham", "kiem tra san pham"))
            {
                result.Intent = "search_product";
                return result;
            }

            return null;
        }

        private async Task<string> GetFallbackOrGeminiReplyAsync(
            string originalMessage,
            ClaimsPrincipal? user,
            ChatIntentResult intent,
            CancellationToken cancellationToken)
        {
            const string fallbackReply = "Tôi chỉ hỗ trợ các nghiệp vụ như tồn kho, sản phẩm, phiếu nhập, phiếu xuất, báo cáo Excel và hướng dẫn sử dụng hệ thống.";

            if (!_geminiService.IsConfigured)
            {
                return fallbackReply;
            }

            var context = await BuildWarehouseContextAsync(user, intent, cancellationToken);
            var reply = await _geminiService.GenerateReplyAsync(originalMessage, context, fallbackReply, cancellationToken);
            return string.IsNullOrWhiteSpace(reply) ? fallbackReply : reply;
        }

        private async Task<string> BuildWarehouseContextAsync(ClaimsPrincipal? user, ChatIntentResult intent, CancellationToken cancellationToken)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Thông tin do backend cung cấp:");
            builder.AppendLine($"- Vai trò hiện tại: {_permissionService.GetRoleLabel(user)}");
            builder.AppendLine($"- Intent dự đoán: {NormalizeIntent(intent.Intent)}");

            var totalProducts = await _inventoryQueryService.GetTotalProductsAsync(cancellationToken);
            var totalQuantity = await _inventoryQueryService.GetTotalInventoryQuantityAsync(cancellationToken);
            builder.AppendLine($"- Tổng số sản phẩm đang quản lý: {totalProducts}");
            builder.AppendLine($"- Tổng tồn kho: {totalQuantity}");

            var keyword = intent.ProductName?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var matchedProducts = await _inventoryQueryService.FindMatchedProductsAsync(keyword, 5, cancellationToken);
                if (matchedProducts.Count > 0)
                {
                    builder.AppendLine("- Sản phẩm liên quan:");
                    builder.AppendLine("| Tên sản phẩm | SKU | Tồn | Tồn tối thiểu |");
                    builder.AppendLine("| --- | --- | ---: | ---: |");
                    foreach (var product in matchedProducts)
                    {
                        builder.AppendLine($"| {product.ProductName} | {product.SKU} | {product.TotalQuantity} {product.Unit} | {product.MinStock} |");
                    }
                }
            }

            if (user?.Identity?.IsAuthenticated == true && (user.IsInRole("Admin") || user.IsInRole("WarehouseStaff")))
            {
                var todayOrderCounts = await _inventoryQueryService.GetTodayOrderCountsAsync(cancellationToken);
                builder.AppendLine($"- Số phiếu nhập hôm nay: {todayOrderCounts.ReceiptCount}");
                builder.AppendLine($"- Số phiếu xuất hôm nay: {todayOrderCounts.IssueCount}");
            }

            builder.AppendLine("- Không được tự bổ sung dữ liệu ngoài những dòng trên.");
            return builder.ToString();
        }

        private async Task<string> GetInventoryOverviewAsync(CancellationToken cancellationToken)
        {
            var totalProducts = await _inventoryQueryService.GetTotalProductsAsync(cancellationToken);
            var totalQuantity = await _inventoryQueryService.GetTotalInventoryQuantityAsync(cancellationToken);
            var lowStockCount = (await _inventoryQueryService.GetLowStockProductsAsync(200, cancellationToken)).Count;

            return $"""
Hiện hệ thống có:
- {totalProducts} sản phẩm
- Tổng tồn kho: {totalQuantity} đơn vị
- {lowStockCount} sản phẩm sắp hết hàng

Bạn muốn kiểm tra tồn kho của sản phẩm nào?
""";
        }

        private async Task<string> GetInventoryAnswerAsync(string? productName, CancellationToken cancellationToken)
        {
            var keyword = productName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return "Bạn vui lòng cung cấp tên hoặc mã sản phẩm để tôi kiểm tra tồn kho.";
            }

            var matchedProducts = await _inventoryQueryService.FindMatchedProductsAsync(keyword, 5, cancellationToken);
            if (matchedProducts.Count == 0)
            {
                return $"Không tìm thấy sản phẩm phù hợp với \"{keyword}\" trong hệ thống.";
            }

            if (matchedProducts.Count == 1)
            {
                var product = matchedProducts[0];
                var status = product.TotalQuantity <= product.MinStock
                    ? "Sản phẩm đang ở mức tồn thấp."
                    : "Mức tồn hiện vẫn an toàn.";

                return $"Sản phẩm {product.ProductName} ({product.SKU}) hiện còn {product.TotalQuantity} {product.Unit}. Tồn tối thiểu là {product.MinStock}. {status}";
            }

            var lines = matchedProducts.Select(x => $"- {x.ProductName} ({x.SKU}): {x.TotalQuantity} {x.Unit}");
            return $"Tôi tìm thấy nhiều sản phẩm phù hợp với \"{keyword}\":\n{string.Join("\n", lines)}";
        }

        private async Task<string> SearchProductsAsync(string? productName, CancellationToken cancellationToken)
        {
            var keyword = productName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return "Bạn hãy nhập tên hoặc mã sản phẩm cần tìm.";
            }

            var products = await _inventoryQueryService.FindMatchedProductsAsync(keyword, 5, cancellationToken);
            if (products.Count == 0)
            {
                return $"Không tìm thấy sản phẩm nào khớp với \"{keyword}\".";
            }

            var lines = products.Select(x =>
                $"- {x.ProductName} ({x.SKU}) | Tồn: {x.TotalQuantity} {x.Unit} | Min: {x.MinStock} | Max: {x.MaxStock}");

            return $"Danh sách sản phẩm phù hợp với \"{keyword}\":\n{string.Join("\n", lines)}";
        }

        private async Task<string> GetRecentImportedProductsAsync(int days, CancellationToken cancellationToken)
        {
            var effectiveDays = days > 0 ? days : 7;
            var products = await _inventoryQueryService.GetRecentImportedProductsAsync(effectiveDays, 10, cancellationToken);
            if (products.Count == 0)
            {
                return $"Không có sản phẩm nào được nhập trong {effectiveDays} ngày gần đây.";
            }

            var lines = products.Select(x => $"- {x.ProductName} ({x.SKU}) - SL: {x.Quantity} - {x.OccurredAt:dd/MM/yyyy HH:mm}");
            return $"Các sản phẩm nhập trong {effectiveDays} ngày gần đây:\n{string.Join("\n", lines)}";
        }

        private async Task<string> GetRecentIssuedProductsAsync(int days, CancellationToken cancellationToken)
        {
            var effectiveDays = days > 0 ? days : 7;
            var products = await _inventoryQueryService.GetRecentIssuedProductsAsync(effectiveDays, 10, cancellationToken);
            if (products.Count == 0)
            {
                return $"Không có sản phẩm nào được xuất trong {effectiveDays} ngày gần đây.";
            }

            var lines = products.Select(x => $"- {x.ProductName} ({x.SKU}) - SL: {x.Quantity} - {x.OccurredAt:dd/MM/yyyy HH:mm}");
            return $"Các sản phẩm xuất trong {effectiveDays} ngày gần đây:\n{string.Join("\n", lines)}";
        }

        private async Task<string> GetReceiptSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var summary = await _inventoryQueryService.GetReceiptSummaryAsync(fromDate, toDate, cancellationToken);
            return $"Từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy} có {summary.Count} phiếu nhập với tổng số lượng {summary.TotalQuantity}.";
        }

        private async Task<string> GetIssueSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var summary = await _inventoryQueryService.GetIssueSummaryAsync(fromDate, toDate, cancellationToken);
            return $"Từ {fromDate:dd/MM/yyyy} đến {toDate:dd/MM/yyyy} có {summary.Count} phiếu xuất với tổng số lượng {summary.TotalQuantity}.";
        }

        private async Task<string> GetLowStockSummaryAsync(CancellationToken cancellationToken)
        {
            var products = await _inventoryQueryService.GetLowStockProductsAsync(5, cancellationToken);
            if (products.Count == 0)
            {
                return "Hiện chưa có sản phẩm nào ở mức sắp hết hàng theo ngưỡng tồn tối thiểu.";
            }

            var lines = products.Select(x => $"- {x.ProductName}: còn {x.TotalQuantity} {x.Unit}, tồn tối thiểu {x.MinStock}");
            return $"Các sản phẩm sắp hết hàng:\n{string.Join("\n", lines)}";
        }

        private async Task<string> GetTopStockProductsAsync(int limit, CancellationToken cancellationToken)
        {
            var products = await _inventoryQueryService.GetTopStockProductsAsync(NormalizeLimit(limit, 5), cancellationToken);
            if (products.Count == 0)
            {
                return "Chưa có dữ liệu tồn kho để thống kê sản phẩm tồn nhiều nhất.";
            }

            var lines = products.Select((x, index) => $"{index + 1}. {x.ProductName} ({x.SKU}) - {x.TotalQuantity} {x.Unit}");
            return $"Top sản phẩm tồn kho nhiều nhất:\n{string.Join("\n", lines)}";
        }

        private async Task<string> GetDailyOrderSummaryAsync(CancellationToken cancellationToken)
        {
            var counts = await _inventoryQueryService.GetTodayOrderCountsAsync(cancellationToken);
            return $"Hôm nay có {counts.ReceiptCount} phiếu nhập và {counts.IssueCount} phiếu xuất trong hệ thống.";
        }

        private async Task<string> GetTotalProductsSummaryAsync(CancellationToken cancellationToken)
        {
            var totalProducts = await _inventoryQueryService.GetTotalProductsAsync(cancellationToken);
            var totalQuantity = await _inventoryQueryService.GetTotalInventoryQuantityAsync(cancellationToken);
            return $"Hệ thống hiện đang quản lý {totalProducts} sản phẩm với tổng tồn kho {totalQuantity} đơn vị.";
        }

        private async Task<string> GetTotalReceiptsSummaryAsync(CancellationToken cancellationToken)
        {
            var totalReceipts = await _inventoryQueryService.GetTotalReceiptsAsync(cancellationToken);
            return $"Tổng số phiếu nhập hiện có trong hệ thống là {totalReceipts}.";
        }

        private async Task<string> GetTotalIssuesSummaryAsync(CancellationToken cancellationToken)
        {
            var totalIssues = await _inventoryQueryService.GetTotalIssuesAsync(cancellationToken);
            return $"Tổng số phiếu xuất hiện có trong hệ thống là {totalIssues}.";
        }

        private async Task<string> GetReorderSuggestionsAsync(CancellationToken cancellationToken)
        {
            var suggestions = await _inventoryQueryService.GetLowStockProductsAsync(5, cancellationToken);
            if (suggestions.Count == 0)
            {
                return "Hiện chưa có sản phẩm nào nằm dưới mức tồn tối thiểu.";
            }

            var lines = suggestions.Select(x =>
            {
                var suggestedQuantity = Math.Max(x.MinStock + 5 - x.TotalQuantity, 1);
                return $"- {x.ProductName}: còn {x.TotalQuantity} {x.Unit}, nên nhập thêm khoảng {suggestedQuantity} {x.Unit}.";
            });

            return $"Đề xuất nhập thêm hàng:\n{string.Join("\n", lines)}";
        }

        private static string GetSystemGuide()
        {
            return """
Hướng dẫn nhanh:
- Vào mục Hàng hóa để xem sản phẩm.
- Vào mục Tồn kho để kiểm tra số lượng.
- Vào mục Nhập hàng hoặc Xuất hàng để xử lý phiếu.
- Bạn cũng có thể hỏi trực tiếp tôi về tồn kho, sản phẩm, thống kê nhập/xuất và xuất báo cáo Excel.
""";
        }

        private static string GetExportExcelGuide()
        {
            return """
Bạn muốn tạo file Excel nào? Hiện tại tôi hỗ trợ:
- Báo cáo tồn kho
- Báo cáo hàng sắp hết
- Báo cáo hàng vượt tồn tối đa
- Báo cáo nhập hàng theo thời gian
- Báo cáo xuất hàng theo thời gian
- Top sản phẩm tồn kho nhiều nhất

Ví dụ:
- Xuất báo cáo tồn kho Excel
- Xuất báo cáo hàng sắp hết
- Xuất báo cáo nhập hàng hôm nay
- Xuất báo cáo xuất hàng 30 ngày
""";
        }

        private static bool NeedsDateRange(string originalMessage, ChatIntentResult intent)
        {
            if (intent.Days > 0 || !string.IsNullOrWhiteSpace(intent.Period))
            {
                return false;
            }

            var normalized = NormalizeText(originalMessage);
            return !ContainsAny(normalized, "hom nay", "trong ngay", "7 ngay", "tuan nay", "30 ngay", "thang nay");
        }

        private static (DateTime FromDate, DateTime ToDate) ResolveReportDateRange(ChatIntentResult intent)
        {
            var today = DateTime.Today;
            var days = intent.Days > 0 ? intent.Days : 1;

            if (!string.IsNullOrWhiteSpace(intent.Period))
            {
                var normalizedPeriod = NormalizeText(intent.Period);
                if (normalizedPeriod.Contains("7", StringComparison.Ordinal))
                {
                    days = 7;
                }
                else if (normalizedPeriod.Contains("30", StringComparison.Ordinal))
                {
                    days = 30;
                }
            }

            var fromDate = today.AddDays(-(days - 1));
            var toDate = today.AddDays(1).AddTicks(-1);
            return (fromDate, toDate);
        }

        private static DateTime ResolveReportFromDate(ChatIntentResult intent) => ResolveReportDateRange(intent).FromDate;

        private static DateTime ResolveReportToDate(ChatIntentResult intent) => ResolveReportDateRange(intent).ToDate;

        private static bool ContainsAny(string source, params string[] keywords)
        {
            return keywords.Any(keyword => source.Contains(keyword, StringComparison.Ordinal));
        }

        private static int ExtractDays(string normalizedMessage)
        {
            var match = Regex.Match(normalizedMessage, @"(\d+)\s*ngay");
            if (match.Success && int.TryParse(match.Groups[1].Value, out var days))
            {
                return days;
            }

            if (ContainsAny(normalizedMessage, "hom nay", "trong ngay"))
            {
                return 1;
            }

            if (ContainsAny(normalizedMessage, "tuan nay", "7 ngay"))
            {
                return 7;
            }

            if (ContainsAny(normalizedMessage, "thang nay", "30 ngay"))
            {
                return 30;
            }

            return 0;
        }

        private static int ExtractLimit(string normalizedMessage)
        {
            var match = Regex.Match(normalizedMessage, @"top\s*(\d+)");
            return match.Success && int.TryParse(match.Groups[1].Value, out var limit) ? limit : 0;
        }

        private static int NormalizeLimit(int limit, int defaultValue)
        {
            return Math.Clamp(limit <= 0 ? defaultValue : limit, 1, 20);
        }

        private static string ExtractPeriod(string normalizedMessage)
        {
            if (ContainsAny(normalizedMessage, "hom nay", "trong ngay"))
            {
                return "today";
            }

            if (ContainsAny(normalizedMessage, "7 ngay", "tuan nay"))
            {
                return "7_days";
            }

            if (ContainsAny(normalizedMessage, "30 ngay", "thang nay"))
            {
                return "30_days";
            }

            return string.Empty;
        }

        private static string ExtractProductKeyword(string originalMessage, string normalizedMessage)
        {
            if (!ContainsAny(normalizedMessage, "san pham", "ma", "sku", "ton kho", "tim"))
            {
                return string.Empty;
            }

            var patterns = new[]
            {
                @"san pham\s+(.+)$",
                @"ma\s+(.+)$",
                @"sku\s+(.+)$"
            };

            foreach (var pattern in patterns)
            {
                var match = Regex.Match(originalMessage, pattern, RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    return match.Groups[1].Value.Trim();
                }
            }

            return string.Empty;
        }

        private static string NormalizeIntent(string? intent)
        {
            return NormalizeText(intent).Replace(' ', '_');
        }

        private static string NormalizeText(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var normalized = input.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);
            foreach (var character in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            return builder.ToString()
                .Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd');
        }

        private sealed class ChatReply
        {
            public string Message { get; private set; } = string.Empty;

            public string? DownloadUrl { get; private set; }

            public string? DownloadFileName { get; private set; }

            public static ChatReply Text(string message) => new() { Message = message };

            public static ChatReply FromReport(ReportFileResult report) => new()
            {
                Message = report.Message,
                DownloadUrl = report.DownloadUrl,
                DownloadFileName = report.FileName
            };
        }
    }
}
