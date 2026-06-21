using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin,WarehouseStaff")]
    public class GoodsReceiptsController : Controller
    {
        private const int PageSize = 10;
        private readonly ApplicationDbContext _context;
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public GoodsReceiptsController(ApplicationDbContext context, IInventoryTransactionService inventoryTransactionService)
        {
            _context = context;
            _inventoryTransactionService = inventoryTransactionService;
        }

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
            var receipts = await _context.GoodsReceipts
                .Include(g => g.Warehouse)
                .Include(g => g.CreatedByUser)
                .AsNoTracking()
                .OrderByDescending(g => g.ReceiptDate)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                receipts = receipts
                    .Where(g =>
                        SearchTextHelper.ContainsNormalized(g.ReceiptNo, searchString) ||
                        SearchTextHelper.ContainsNormalized(g.Warehouse?.WarehouseCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(g.Warehouse?.WarehouseName, searchString) ||
                        SearchTextHelper.ContainsNormalized(g.CreatedByUser?.FullName, searchString) ||
                        SearchTextHelper.ContainsNormalized(g.CreatedByUser?.Email, searchString))
                    .ToList();
            }

            return View(await PaginatedList<GoodsReceipt>.CreateAsync(receipts, pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string term)
        {
            var receipts = await _context.GoodsReceipts
                .Include(g => g.Warehouse)
                .Include(g => g.CreatedByUser)
                .AsNoTracking()
                .OrderByDescending(g => g.ReceiptDate)
                .ToListAsync();

            var result = receipts
                .Where(g =>
                    SearchTextHelper.ContainsNormalized(g.ReceiptNo, term) ||
                    SearchTextHelper.ContainsNormalized(g.Warehouse?.WarehouseCode, term) ||
                    SearchTextHelper.ContainsNormalized(g.CreatedByUser?.FullName, term))
                .Select(g => g.ReceiptNo)
                .Distinct()
                .Take(3)
                .ToList();

            return Json(result);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var receipt = await _context.GoodsReceipts
                .Include(g => g.Warehouse)
                .Include(g => g.CreatedByUser)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Product)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Location)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (receipt == null) return NotFound();

            return View(receipt);
        }

        public async Task<IActionResult> ExportExcel(int? id)
        {
            if (id == null) return NotFound();

            var receipt = await _context.GoodsReceipts
                .Include(g => g.Warehouse)
                .Include(g => g.CreatedByUser)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Product)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Location)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (receipt == null) return NotFound();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("PhieuNhap");

            worksheet.Cell(1, 1).Value = "CHI TIET PHIEU NHAP KHO";
            worksheet.Range(1, 1, 1, 6).Merge().Style.Font.SetBold().Font.FontSize = 16;

            worksheet.Cell(3, 1).Value = "Ma phieu";
            worksheet.Cell(3, 2).Value = receipt.ReceiptNo;
            worksheet.Cell(4, 1).Value = "Kho";
            worksheet.Cell(4, 2).Value = receipt.Warehouse?.WarehouseName ?? string.Empty;
            worksheet.Cell(5, 1).Value = "Ngay nhap";
            worksheet.Cell(5, 2).Value = receipt.ReceiptDate;
            worksheet.Cell(5, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            worksheet.Cell(6, 1).Value = "Nguoi lap";
            worksheet.Cell(6, 2).Value = receipt.CreatedByUser?.FullName ?? receipt.CreatedByUser?.Email ?? string.Empty;

            WriteHeaderRow(worksheet, 8, "STT", "SKU", "Ten san pham", "Vi tri", "So luong", "Don vi");

            var row = 9;
            var index = 1;
            foreach (var detail in receipt.Details ?? [])
            {
                worksheet.Cell(row, 1).Value = index++;
                worksheet.Cell(row, 2).Value = detail.Product?.SKU ?? string.Empty;
                worksheet.Cell(row, 3).Value = detail.Product?.ProductName ?? string.Empty;
                worksheet.Cell(row, 4).Value = detail.Location?.LocationName ?? string.Empty;
                worksheet.Cell(row, 5).Value = detail.Quantity;
                worksheet.Cell(row, 6).Value = detail.Product?.Unit ?? string.Empty;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PhieuNhap_{receipt.ReceiptNo}.xlsx");
        }

        public IActionResult Create()
        {
            ViewBag.SuggestedReceiptNo = $"GR-{DateTime.Now:yyyyMMdd-HHmm}";

            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");
            ViewBag.Products = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new
                {
                    id = p.Id,
                    productName = p.ProductName,
                    sku = p.SKU
                })
                .ToList();

            ViewBag.Locations = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new
                {
                    id = l.Id,
                    locationName = l.LocationName,
                    locationCode = l.LocationCode
                })
                .ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoodsReceipt goodsReceipt)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            goodsReceipt.CreatedByUserId = userId;
            goodsReceipt.ReceiptDate = DateTime.Now;

            if (goodsReceipt.Details == null || !goodsReceipt.Details.Any())
            {
                ModelState.AddModelError("", "❌ Phiếu nhập kho phải có ít nhất một mặt hàng!");
            }

            if (ModelState.IsValid)
            {
                using var dbTransaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.Add(goodsReceipt);
                    await _context.SaveChangesAsync();

                    foreach (var detail in goodsReceipt.Details!)
                    {
                        await _inventoryTransactionService.ApplyChangeAsync(
                            detail.ProductId,
                            goodsReceipt.WarehouseId,
                            detail.LocationId,
                            detail.Quantity,
                            "Receipt",
                            goodsReceipt.ReceiptNo,
                            userId,
                            "Nhap kho tu phieu nhap.");
                    }

                    await _context.SaveChangesAsync();
                    await dbTransaction.CommitAsync();

                    TempData["SuccessMessage"] = $"🎉 Đã nhập kho thành công phiếu {goodsReceipt.ReceiptNo} và cập nhật số lượng tồn!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await dbTransaction.RollbackAsync();
                    ModelState.AddModelError("", $"❌ Đã xảy ra lỗi hệ thống: {ex.Message}. Vui lòng thử lại!");
                }
            }

            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", goodsReceipt.WarehouseId);
            ViewBag.Products = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new
                {
                    id = p.Id,
                    productName = p.ProductName,
                    sku = p.SKU
                })
                .ToList();

            ViewBag.Locations = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new
                {
                    id = l.Id,
                    locationName = l.LocationName,
                    locationCode = l.LocationCode
                })
                .ToList();

            return View(goodsReceipt);
        }

        private static void WriteHeaderRow(IXLWorksheet worksheet, int row, params string[] headers)
        {
            for (var i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cell(row, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            }
        }
    }
}
