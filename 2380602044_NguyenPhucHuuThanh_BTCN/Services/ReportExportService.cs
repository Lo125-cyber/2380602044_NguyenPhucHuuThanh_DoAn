using ClosedXML.Excel;
using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class ReportExportService : IReportExportService
    {
        private readonly IInventoryQueryService _inventoryQueryService;
        private readonly ApplicationDbContext _context;

        public ReportExportService(IInventoryQueryService inventoryQueryService, ApplicationDbContext context)
        {
            _inventoryQueryService = inventoryQueryService;
            _context = context;
        }

        public async Task<ReportFileResult> ExportInventoryAsync(CancellationToken cancellationToken)
        {
            var items = await _inventoryQueryService.GetAllProductStocksAsync(cancellationToken);
            return CreateWorkbook("bao-cao-ton-kho", "Ton kho", worksheet =>
            {
                WriteHeaders(worksheet, "Ma san pham", "Ten san pham", "Don vi tinh", "So luong ton", "Ton toi thieu", "Ton toi da");
                var row = 2;
                foreach (var item in items)
                {
                    worksheet.Cell(row, 1).Value = item.SKU;
                    worksheet.Cell(row, 2).Value = item.ProductName;
                    worksheet.Cell(row, 3).Value = item.Unit;
                    worksheet.Cell(row, 4).Value = item.TotalQuantity;
                    worksheet.Cell(row, 5).Value = item.MinStock;
                    worksheet.Cell(row, 6).Value = item.MaxStock;
                    row++;
                }
            });
        }

        public async Task<ReportFileResult> ExportLowStockAsync(CancellationToken cancellationToken)
        {
            var items = await _inventoryQueryService.GetLowStockProductsAsync(200, cancellationToken);
            return CreateWorkbook("bao-cao-san-pham-sap-het-hang", "Sap het hang", worksheet =>
            {
                WriteHeaders(worksheet, "Ma san pham", "Ten san pham", "So luong ton", "Ton toi thieu", "Can nhap them");
                var row = 2;
                foreach (var item in items)
                {
                    worksheet.Cell(row, 1).Value = item.SKU;
                    worksheet.Cell(row, 2).Value = item.ProductName;
                    worksheet.Cell(row, 3).Value = item.TotalQuantity;
                    worksheet.Cell(row, 4).Value = item.MinStock;
                    worksheet.Cell(row, 5).Value = Math.Max(item.MinStock + 5 - item.TotalQuantity, 1);
                    row++;
                }
            });
        }

        public async Task<ReportFileResult> ExportOverStockAsync(CancellationToken cancellationToken)
        {
            var items = await _inventoryQueryService.GetOverStockProductsAsync(200, cancellationToken);
            return CreateWorkbook("bao-cao-vuot-ton", "Vuot ton", worksheet =>
            {
                WriteHeaders(worksheet, "Ma san pham", "Ten san pham", "So luong ton", "Ton toi da", "Vuot");
                var row = 2;
                foreach (var item in items)
                {
                    worksheet.Cell(row, 1).Value = item.SKU;
                    worksheet.Cell(row, 2).Value = item.ProductName;
                    worksheet.Cell(row, 3).Value = item.TotalQuantity;
                    worksheet.Cell(row, 4).Value = item.MaxStock;
                    worksheet.Cell(row, 5).Value = item.TotalQuantity - item.MaxStock;
                    row++;
                }
            });
        }

        public async Task<ReportFileResult> ExportTopStockAsync(int limit, CancellationToken cancellationToken)
        {
            var items = await _inventoryQueryService.GetTopStockProductsAsync(Math.Clamp(limit, 1, 20), cancellationToken);
            return CreateWorkbook("bao-cao-top-ton-kho", "Top ton kho", worksheet =>
            {
                WriteHeaders(worksheet, "Xep hang", "Ma san pham", "Ten san pham", "Don vi tinh", "So luong ton");
                var row = 2;
                var rank = 1;
                foreach (var item in items)
                {
                    worksheet.Cell(row, 1).Value = rank++;
                    worksheet.Cell(row, 2).Value = item.SKU;
                    worksheet.Cell(row, 3).Value = item.ProductName;
                    worksheet.Cell(row, 4).Value = item.Unit;
                    worksheet.Cell(row, 5).Value = item.TotalQuantity;
                    row++;
                }
            }, includeMonth: false);
        }

        public async Task<ReportFileResult> ExportReceiptReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var receipts = await _inventoryQueryService.GetReceiptsAsync(fromDate, toDate, cancellationToken);
            return CreateWorkbook("bao-cao-nhap-kho", "Nhap kho", worksheet =>
            {
                WriteHeaders(worksheet, "Ma phieu nhap", "Ngay nhap", "Tong so luong", "Nguoi tao");
                var row = 2;
                foreach (var receipt in receipts)
                {
                    worksheet.Cell(row, 1).Value = receipt.ReceiptNo;
                    worksheet.Cell(row, 2).Value = receipt.ReceiptDate;
                    worksheet.Cell(row, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    worksheet.Cell(row, 3).Value = receipt.Details?.Sum(x => x.Quantity) ?? 0;
                    worksheet.Cell(row, 4).Value = receipt.CreatedByUser?.FullName
                        ?? receipt.CreatedByUser?.UserName
                        ?? receipt.CreatedByUserId
                        ?? string.Empty;
                    row++;
                }
            }, includeMonth: true);
        }

        public async Task<ReportFileResult> ExportIssueReportAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
        {
            var issues = await _inventoryQueryService.GetIssuesAsync(fromDate, toDate, cancellationToken);
            return CreateWorkbook("bao-cao-xuat-kho", "Xuat kho", worksheet =>
            {
                WriteHeaders(worksheet, "Ma phieu xuat", "Ngay xuat", "Tong so luong", "Nguoi tao");
                var row = 2;
                foreach (var issue in issues)
                {
                    worksheet.Cell(row, 1).Value = issue.IssueNo;
                    worksheet.Cell(row, 2).Value = issue.IssueDate;
                    worksheet.Cell(row, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    worksheet.Cell(row, 3).Value = issue.Details?.Sum(x => x.Quantity) ?? 0;
                    worksheet.Cell(row, 4).Value = issue.CreatedByUser?.FullName
                        ?? issue.CreatedByUser?.UserName
                        ?? issue.CreatedByUserId
                        ?? string.Empty;
                    row++;
                }
            }, includeMonth: true);
        }

        public async Task<ReportFileResult> ExportStockDiscrepancyReportAsync(CancellationToken cancellationToken)
        {
            var adjustments = await _context.StockAdjustments
                .AsNoTracking()
                .Include(x => x.Product)
                .Include(x => x.Warehouse)
                .Include(x => x.Location)
                .Include(x => x.CreatedByUser)
                .Include(x => x.ApprovedByUser)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync(cancellationToken);

            return CreateWorkbook("bao-cao-chenh-lech-kho", "Chenh lech kho", worksheet =>
            {
                WriteHeaders(worksheet,
                    "Ma phieu dieu chinh",
                    "Ma phieu kiem ke",
                    "San pham",
                    "SKU",
                    "Kho",
                    "Vi tri",
                    "So he thong",
                    "So thuc te",
                    "Chenh lech",
                    "Trang thai",
                    "Ly do chenh lech",
                    "Nguoi tao",
                    "Nguoi duyet",
                    "Thoi gian duyet");

                var row = 2;
                foreach (var item in adjustments)
                {
                    worksheet.Cell(row, 1).Value = item.AdjustmentNo;
                    worksheet.Cell(row, 2).Value = item.StockCountId.HasValue ? $"KK-{item.StockCountId}" : string.Empty;
                    worksheet.Cell(row, 3).Value = item.Product?.ProductName ?? string.Empty;
                    worksheet.Cell(row, 4).Value = item.Product?.SKU ?? string.Empty;
                    worksheet.Cell(row, 5).Value = item.Warehouse?.WarehouseName ?? string.Empty;
                    worksheet.Cell(row, 6).Value = item.Location?.LocationCode ?? string.Empty;
                    worksheet.Cell(row, 7).Value = item.SystemQty;
                    worksheet.Cell(row, 8).Value = item.ActualQty;
                    worksheet.Cell(row, 9).Value = item.AdjustQty;
                    worksheet.Cell(row, 10).Value = item.Status;
                    worksheet.Cell(row, 11).Value = item.Reason;
                    worksheet.Cell(row, 12).Value = item.CreatedByUser?.FullName ?? item.CreatedByUser?.Email ?? string.Empty;
                    worksheet.Cell(row, 13).Value = item.ApprovedByUser?.FullName ?? item.ApprovedByUser?.Email ?? string.Empty;
                    worksheet.Cell(row, 14).Value = item.ApprovedAt;
                    worksheet.Cell(row, 14).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    row++;
                }
            });
        }

        private static void WriteHeaders(IXLWorksheet worksheet, params string[] headers)
        {
            for (var i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
            }
        }

        private static ReportFileResult CreateWorkbook(string filePrefix, string sheetName, Action<IXLWorksheet> buildWorksheet, bool includeMonth = false)
        {
            var reportsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "reports");
            Directory.CreateDirectory(reportsDirectory);

            var suffix = includeMonth
                ? DateTime.Now.ToString("yyyy-MM")
                : DateTime.Now.ToString("yyyy-MM-dd");
            var fileName = $"{filePrefix}-{suffix}.xlsx";
            var filePath = Path.Combine(reportsDirectory, fileName);

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(sheetName);
            buildWorksheet(worksheet);
            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);

            return new ReportFileResult
            {
                FileName = fileName,
                DownloadUrl = $"/reports/{fileName}",
                Message = "Da tao bao cao Excel thanh cong."
            };
        }
    }
}
