using _2380602044_NguyenPhucHuuThanh_BTCN.Models;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IInventoryQueryService
    {
        Task<List<ProductStockInfo>> FindMatchedProductsAsync(string keyword, int take, CancellationToken cancellationToken);

        Task<List<ProductStockInfo>> GetAllProductStocksAsync(CancellationToken cancellationToken);

        Task<List<ProductStockInfo>> GetLowStockProductsAsync(int take, CancellationToken cancellationToken);

        Task<List<ProductStockInfo>> GetOverStockProductsAsync(int take, CancellationToken cancellationToken);

        Task<List<ProductStockInfo>> GetTopStockProductsAsync(int take, CancellationToken cancellationToken);

        Task<List<InventoryMovementInfo>> GetRecentImportedProductsAsync(int days, int take, CancellationToken cancellationToken);

        Task<List<InventoryMovementInfo>> GetRecentIssuedProductsAsync(int days, int take, CancellationToken cancellationToken);

        Task<int> GetTotalProductsAsync(CancellationToken cancellationToken);

        Task<int> GetTotalInventoryQuantityAsync(CancellationToken cancellationToken);

        Task<int> GetTotalReceiptsAsync(CancellationToken cancellationToken);

        Task<int> GetTotalIssuesAsync(CancellationToken cancellationToken);

        Task<(int ReceiptCount, int IssueCount)> GetTodayOrderCountsAsync(CancellationToken cancellationToken);

        Task<(int Count, int TotalQuantity)> GetReceiptSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);

        Task<(int Count, int TotalQuantity)> GetIssueSummaryAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);

        Task<List<GoodsReceipt>> GetReceiptsAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);

        Task<List<GoodsIssue>> GetIssuesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);
    }
}
