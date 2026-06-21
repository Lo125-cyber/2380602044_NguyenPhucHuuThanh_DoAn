using _2380602044_NguyenPhucHuuThanh_BTCN.Models;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IReportExportService
    {
        Task<ReportFileResult> ExportInventoryAsync(CancellationToken cancellationToken);

        Task<ReportFileResult> ExportLowStockAsync(CancellationToken cancellationToken);

        Task<ReportFileResult> ExportOverStockAsync(CancellationToken cancellationToken);

        Task<ReportFileResult> ExportTopStockAsync(int limit, CancellationToken cancellationToken);

        Task<ReportFileResult> ExportReceiptReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);

        Task<ReportFileResult> ExportIssueReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken);

        Task<ReportFileResult> ExportStockDiscrepancyReportAsync(CancellationToken cancellationToken);
    }
}
