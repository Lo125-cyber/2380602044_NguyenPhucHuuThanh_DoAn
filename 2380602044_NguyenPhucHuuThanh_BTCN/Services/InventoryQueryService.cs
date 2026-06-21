using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class InventoryQueryService : IInventoryQueryService
    {
        private readonly ApplicationDbContext _context;

        public InventoryQueryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductStockInfo>> FindMatchedProductsAsync(string keyword, int take, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return [];
            }

            var normalizedKeyword = NormalizeText(keyword);
            return (await BuildProductStockQuery()
                    .OrderBy(x => x.ProductName)
                    .ToListAsync(cancellationToken))
                .Where(x => NormalizeText(x.ProductName).Contains(normalizedKeyword, StringComparison.Ordinal)
                    || NormalizeText(x.SKU).Contains(normalizedKeyword, StringComparison.Ordinal))
                .Take(Math.Max(take, 1))
                .ToList();
        }

        public Task<List<ProductStockInfo>> GetAllProductStocksAsync(CancellationToken cancellationToken)
        {
            return BuildProductStockQuery()
                .OrderBy(x => x.ProductName)
                .ToListAsync(cancellationToken);
        }

        public Task<List<ProductStockInfo>> GetLowStockProductsAsync(int take, CancellationToken cancellationToken)
        {
            return BuildProductStockQuery()
                .Where(x => x.TotalQuantity <= x.MinStock)
                .OrderBy(x => x.TotalQuantity)
                .ThenBy(x => x.ProductName)
                .Take(Math.Max(take, 1))
                .ToListAsync(cancellationToken);
        }

        public Task<List<ProductStockInfo>> GetOverStockProductsAsync(int take, CancellationToken cancellationToken)
        {
            return BuildProductStockQuery()
                .Where(x => x.TotalQuantity > x.MaxStock)
                .OrderByDescending(x => x.TotalQuantity)
                .ThenBy(x => x.ProductName)
                .Take(Math.Max(take, 1))
                .ToListAsync(cancellationToken);
        }

        public Task<List<ProductStockInfo>> GetTopStockProductsAsync(int take, CancellationToken cancellationToken)
        {
            return BuildProductStockQuery()
                .OrderByDescending(x => x.TotalQuantity)
                .ThenBy(x => x.ProductName)
                .Take(Math.Max(take, 1))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<InventoryMovementInfo>> GetRecentImportedProductsAsync(int days, int take, CancellationToken cancellationToken)
        {
            var effectiveDays = days > 0 ? days : 7;
            var fromDate = DateTime.Now.AddDays(-effectiveDays);

            return await _context.GoodsReceiptDetails
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.GoodsReceipt)
                .Where(x => x.GoodsReceipt != null && x.GoodsReceipt.ReceiptDate >= fromDate)
                .OrderByDescending(x => x.GoodsReceipt!.ReceiptDate)
                .Take(Math.Max(take, 1))
                .Select(x => new InventoryMovementInfo
                {
                    ProductName = x.Product != null ? x.Product.ProductName : string.Empty,
                    SKU = x.Product != null ? x.Product.SKU : string.Empty,
                    Quantity = x.Quantity,
                    OccurredAt = x.GoodsReceipt != null ? x.GoodsReceipt.ReceiptDate : DateTime.Now
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<List<InventoryMovementInfo>> GetRecentIssuedProductsAsync(int days, int take, CancellationToken cancellationToken)
        {
            var effectiveDays = days > 0 ? days : 7;
            var fromDate = DateTime.Now.AddDays(-effectiveDays);

            return await _context.GoodsIssueDetails
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.GoodsIssue)
                .Where(x => x.GoodsIssue != null && x.GoodsIssue.IssueDate >= fromDate)
                .OrderByDescending(x => x.GoodsIssue!.IssueDate)
                .Take(Math.Max(take, 1))
                .Select(x => new InventoryMovementInfo
                {
                    ProductName = x.Product != null ? x.Product.ProductName : string.Empty,
                    SKU = x.Product != null ? x.Product.SKU : string.Empty,
                    Quantity = x.Quantity,
                    OccurredAt = x.GoodsIssue != null ? x.GoodsIssue.IssueDate : DateTime.Now
                })
                .ToListAsync(cancellationToken);
        }

        public Task<int> GetTotalProductsAsync(CancellationToken cancellationToken)
        {
            return _context.Products.CountAsync(x => !x.IsDeleted, cancellationToken);
        }

        public async Task<int> GetTotalInventoryQuantityAsync(CancellationToken cancellationToken)
        {
            return await _context.Inventories.SumAsync(x => (int?)x.Quantity, cancellationToken) ?? 0;
        }

        public Task<int> GetTotalReceiptsAsync(CancellationToken cancellationToken)
        {
            return _context.GoodsReceipts.CountAsync(cancellationToken);
        }

        public Task<int> GetTotalIssuesAsync(CancellationToken cancellationToken)
        {
            return _context.GoodsIssues.CountAsync(cancellationToken);
        }

        public async Task<(int ReceiptCount, int IssueCount)> GetTodayOrderCountsAsync(CancellationToken cancellationToken)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var receiptCount = await _context.GoodsReceipts.CountAsync(x => x.ReceiptDate >= today && x.ReceiptDate < tomorrow, cancellationToken);
            var issueCount = await _context.GoodsIssues.CountAsync(x => x.IssueDate >= today && x.IssueDate < tomorrow, cancellationToken);
            return (receiptCount, issueCount);
        }

        public async Task<(int Count, int TotalQuantity)> GetReceiptSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var receipts = await _context.GoodsReceipts
                .AsNoTracking()
                .Include(x => x.Details)
                .Where(x => x.ReceiptDate >= fromDate && x.ReceiptDate <= toDate)
                .ToListAsync(cancellationToken);

            return (receipts.Count, receipts.Sum(x => x.Details?.Sum(d => d.Quantity) ?? 0));
        }

        public async Task<(int Count, int TotalQuantity)> GetIssueSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var issues = await _context.GoodsIssues
                .AsNoTracking()
                .Include(x => x.Details)
                .Where(x => x.IssueDate >= fromDate && x.IssueDate <= toDate)
                .ToListAsync(cancellationToken);

            return (issues.Count, issues.Sum(x => x.Details?.Sum(d => d.Quantity) ?? 0));
        }

        public Task<List<GoodsReceipt>> GetReceiptsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            return _context.GoodsReceipts
                .AsNoTracking()
                .Include(x => x.Warehouse)
                .Include(x => x.CreatedByUser)
                .Include(x => x.Details)
                .Where(x => x.ReceiptDate >= fromDate && x.ReceiptDate <= toDate)
                .OrderByDescending(x => x.ReceiptDate)
                .ToListAsync(cancellationToken);
        }

        public Task<List<GoodsIssue>> GetIssuesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            return _context.GoodsIssues
                .AsNoTracking()
                .Include(x => x.Warehouse)
                .Include(x => x.CreatedByUser)
                .Include(x => x.Details)
                .Where(x => x.IssueDate >= fromDate && x.IssueDate <= toDate)
                .OrderByDescending(x => x.IssueDate)
                .ToListAsync(cancellationToken);
        }

        private IQueryable<ProductStockInfo> BuildProductStockQuery()
        {
            return _context.Products
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .Select(x => new ProductStockInfo
                {
                    ProductId = x.Id,
                    ProductName = x.ProductName,
                    SKU = x.SKU,
                    Unit = string.IsNullOrWhiteSpace(x.Unit) ? "don vi" : x.Unit!,
                    MinStock = x.MinStock,
                    MaxStock = x.MaxStock,
                    TotalQuantity = _context.Inventories
                        .Where(i => i.ProductId == x.Id)
                        .Select(i => (int?)i.Quantity)
                        .Sum() ?? 0
                });
        }

        private static string NormalizeText(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var normalized = input.Trim().ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
            var builder = new System.Text.StringBuilder(normalized.Length);
            foreach (var character in normalized)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character == 'd' ? character : character);
                }
            }

            return builder.ToString()
                .Normalize(System.Text.NormalizationForm.FormC)
                .Replace('đ', 'd');
        }
    }
}
