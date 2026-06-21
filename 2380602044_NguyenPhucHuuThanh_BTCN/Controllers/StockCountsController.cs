using System.Security.Claims;
using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize]
    public class StockCountsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPermissionService _permissionService;

        public StockCountsController(ApplicationDbContext context, IPermissionService permissionService)
        {
            _context = context;
            _permissionService = permissionService;
        }

        public async Task<IActionResult> Index()
        {
            var denial = DenyIfMissing("inventory_count.view");
            if (denial != null)
            {
                return denial;
            }

            var items = await _context.StockCounts
                .Include(s => s.Warehouse)
                .Include(s => s.CreatedByUser)
                .Where(s => s.Warehouse != null && !s.Warehouse.IsDeleted)
                .OrderByDescending(s => s.CountDate)
                .ToListAsync();

            return View(items);
        }

        public async Task<IActionResult> Details(int? id)
        {
            var denial = DenyIfMissing("inventory_count.view");
            if (denial != null)
            {
                return denial;
            }

            if (id == null)
            {
                return NotFound();
            }

            var stockCount = await _context.StockCounts
                .Include(s => s.Warehouse)
                .Include(s => s.CreatedByUser)
                .Include(s => s.Details!)
                    .ThenInclude(d => d.Product)
                .Include(s => s.Details!)
                    .ThenInclude(d => d.Location)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (stockCount == null)
            {
                return NotFound();
            }

            ViewBag.GeneratedAdjustments = await _context.StockAdjustments
                .AsNoTracking()
                .Where(x => x.StockCountId == stockCount.Id)
                .OrderBy(x => x.Id)
                .ToListAsync();

            return View(stockCount);
        }

        public async Task<IActionResult> ExportExcel(int? id)
        {
            var denial = DenyIfMissing("inventory_count.view");
            if (denial != null)
            {
                return denial;
            }

            if (id == null)
            {
                return NotFound();
            }

            var stockCount = await _context.StockCounts
                .Include(s => s.Warehouse)
                .Include(s => s.CreatedByUser)
                .Include(s => s.Details!)
                    .ThenInclude(d => d.Product)
                .Include(s => s.Details!)
                    .ThenInclude(d => d.Location)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (stockCount == null)
            {
                return NotFound();
            }

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("KiemKeKho");

            worksheet.Cell(1, 1).Value = "CHI TIET PHIEU KIEM KE";
            worksheet.Range(1, 1, 1, 8).Merge().Style.Font.SetBold().Font.FontSize = 16;

            worksheet.Cell(3, 1).Value = "Ma phieu";
            worksheet.Cell(3, 2).Value = stockCount.CountNo;
            worksheet.Cell(4, 1).Value = "Kho";
            worksheet.Cell(4, 2).Value = stockCount.Warehouse?.WarehouseName ?? string.Empty;
            worksheet.Cell(5, 1).Value = "Ngay kiem ke";
            worksheet.Cell(5, 2).Value = stockCount.CountDate;
            worksheet.Cell(5, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            worksheet.Cell(6, 1).Value = "Nguoi tao";
            worksheet.Cell(6, 2).Value = stockCount.CreatedByUser?.FullName ?? stockCount.CreatedByUser?.Email ?? string.Empty;

            WriteHeaderRow(worksheet, 8, "STT", "SKU", "Ten san pham", "Vi tri", "So he thong", "So thuc te", "Chenh lech", "Ly do");

            var row = 9;
            var stt = 1;
            foreach (var detail in stockCount.Details ?? [])
            {
                worksheet.Cell(row, 1).Value = stt++;
                worksheet.Cell(row, 2).Value = detail.Product?.SKU ?? string.Empty;
                worksheet.Cell(row, 3).Value = detail.Product?.ProductName ?? string.Empty;
                worksheet.Cell(row, 4).Value = detail.Location?.LocationCode ?? string.Empty;
                worksheet.Cell(row, 5).Value = detail.SystemQty;
                worksheet.Cell(row, 6).Value = detail.ActualQty;
                worksheet.Cell(row, 7).Value = detail.Difference;
                worksheet.Cell(row, 8).Value = detail.DifferenceReason ?? string.Empty;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"KiemKeKho_{stockCount.CountNo}.xlsx");
        }

        public IActionResult Create()
        {
            var denial = DenyIfMissing("inventory_count.create");
            if (denial != null)
            {
                return denial;
            }

            LoadReferenceData();
            return View(new StockCount
            {
                CountDate = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockCount stockCount)
        {
            var denial = DenyIfMissing("inventory_count.create");
            if (denial != null)
            {
                return denial;
            }

            stockCount.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            stockCount.CreatedDate = DateTime.Now;

            if (stockCount.Details == null || !stockCount.Details.Any())
            {
                ModelState.AddModelError(string.Empty, "Vui long them it nhat mot san pham de tien hanh kiem ke.");
            }

            await ValidateStockCountAsync(stockCount);

            if (!ModelState.IsValid)
            {
                LoadReferenceData(stockCount.WarehouseId);
                return View(stockCount);
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.StockCounts.Add(stockCount);
                await _context.SaveChangesAsync();

                var discrepancyDetails = stockCount.Details!
                    .Where(x => x.Difference != 0)
                    .ToList();

                var sequence = 1;
                foreach (var detail in discrepancyDetails)
                {
                    _context.StockAdjustments.Add(new StockAdjustment
                    {
                        AdjustmentNo = GenerateAdjustmentNo(sequence++),
                        ProductId = detail.ProductId,
                        WarehouseId = stockCount.WarehouseId,
                        LocationId = detail.LocationId,
                        AdjustQty = detail.Difference,
                        SystemQty = detail.SystemQty,
                        ActualQty = detail.ActualQty,
                        Reason = detail.DifferenceReason!.Trim(),
                        CreatedDate = DateTime.Now,
                        Status = "Pending",
                        StockCountId = stockCount.Id,
                        StockCountDetailId = detail.Id,
                        CreatedByUserId = stockCount.CreatedByUserId
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = discrepancyDetails.Count == 0
                    ? "Da tao phieu kiem ke thanh cong. Khong phat sinh chenhlech."
                    : $"Da tao phieu kiem ke va {discrepancyDetails.Count} phieu dieu chinh cho cac dong chenhlech.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Co loi xay ra khi luu phieu kiem ke: " + ex.Message);
                LoadReferenceData(stockCount.WarehouseId);
                return View(stockCount);
            }
        }

        private async Task ValidateStockCountAsync(StockCount stockCount)
        {
            if (string.IsNullOrWhiteSpace(stockCount.CountNo))
            {
                ModelState.AddModelError(nameof(stockCount.CountNo), "Ma phieu kiem ke khong duoc de trong.");
            }
            else if (await _context.StockCounts.AnyAsync(x => x.CountNo == stockCount.CountNo && x.Id != stockCount.Id))
            {
                ModelState.AddModelError(nameof(stockCount.CountNo), "Ma phieu kiem ke da ton tai.");
            }

            var warehouse = await _context.Warehouses
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == stockCount.WarehouseId && !w.IsDeleted);

            if (warehouse == null)
            {
                ModelState.AddModelError(nameof(stockCount.WarehouseId), "Kho kiem ke khong ton tai hoac da ngung su dung.");
            }

            var duplicatedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < stockCount.Details?.Count; i++)
            {
                var detail = stockCount.Details.ElementAt(i);
                var prefix = $"Details[{i}]";

                var product = await _context.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == detail.ProductId && !p.IsDeleted);
                if (product == null)
                {
                    ModelState.AddModelError($"{prefix}.ProductId", "San pham kiem ke khong hop le.");
                }

                var location = await _context.Locations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == detail.LocationId && !l.IsDeleted);
                if (location == null)
                {
                    ModelState.AddModelError($"{prefix}.LocationId", "Vi tri luu kho khong hop le.");
                    continue;
                }

                if (location.WarehouseId != stockCount.WarehouseId)
                {
                    ModelState.AddModelError($"{prefix}.LocationId", "Vi tri phai thuoc dung kho dang kiem ke.");
                }

                var compositeKey = $"{detail.ProductId}:{detail.LocationId}";
                if (!duplicatedKeys.Add(compositeKey))
                {
                    ModelState.AddModelError(string.Empty, "Khong duoc trung san pham va vi tri trong cung mot phieu kiem ke.");
                }

                var systemQty = await _context.Inventories
                    .Where(x => x.ProductId == detail.ProductId
                        && x.WarehouseId == stockCount.WarehouseId
                        && x.LocationId == detail.LocationId)
                    .Select(x => (int?)x.Quantity)
                    .FirstOrDefaultAsync() ?? 0;

                detail.SystemQty = systemQty;
                detail.Difference = detail.ActualQty - systemQty;

                if (detail.Difference != 0 && string.IsNullOrWhiteSpace(detail.DifferenceReason))
                {
                    ModelState.AddModelError($"{prefix}.DifferenceReason", "Can nhap ly do khi co chenhlech kho.");
                }
            }
        }

        private void LoadReferenceData(int? warehouseId = null)
        {
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", warehouseId);
            ViewBag.ProductId = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new { value = p.Id, text = p.ProductName })
                .ToList();
            ViewBag.LocationId = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new { value = l.Id, text = l.LocationCode })
                .ToList();
        }

        private IActionResult? DenyIfMissing(string permission)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            return _permissionService.HasPermission(User, permission) ? null : Forbid();
        }

        private static string GenerateAdjustmentNo(int sequence)
        {
            return $"ADJ-{DateTime.Now:yyyyMMddHHmmssfff}-{sequence:D2}";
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
