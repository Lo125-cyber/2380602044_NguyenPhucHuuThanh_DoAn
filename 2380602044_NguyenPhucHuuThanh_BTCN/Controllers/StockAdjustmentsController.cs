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
    public class StockAdjustmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPermissionService _permissionService;
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public StockAdjustmentsController(
            ApplicationDbContext context,
            IPermissionService permissionService,
            IInventoryTransactionService inventoryTransactionService)
        {
            _context = context;
            _permissionService = permissionService;
            _inventoryTransactionService = inventoryTransactionService;
        }

        public async Task<IActionResult> Index()
        {
            var denial = DenyIfMissing("inventory_count.view");
            if (denial != null)
            {
                return denial;
            }

            var items = await _context.StockAdjustments
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .Include(s => s.CreatedByUser)
                .Include(s => s.ApprovedByUser)
                .Where(s => s.Product != null
                    && s.Location != null
                    && s.Warehouse != null
                    && !s.Product.IsDeleted
                    && !s.Location.IsDeleted
                    && !s.Warehouse.IsDeleted)
                .OrderByDescending(s => s.CreatedDate)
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

            var stockAdjustment = await _context.StockAdjustments
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .Include(s => s.StockCount)
                .Include(s => s.CreatedByUser)
                .Include(s => s.ApprovedByUser)
                .Include(s => s.RejectedByUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockAdjustment == null)
            {
                return NotFound();
            }

            ViewBag.CanApprove = _permissionService.HasPermission(User, "stock_adjustment.approve");
            ViewBag.CanReject = _permissionService.HasPermission(User, "stock_adjustment.reject");
            return View(stockAdjustment);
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

            var stockAdjustment = await _context.StockAdjustments
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .Include(s => s.CreatedByUser)
                .Include(s => s.ApprovedByUser)
                .Include(s => s.RejectedByUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockAdjustment == null)
            {
                return NotFound();
            }

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("DieuChinhTon");

            worksheet.Cell(1, 1).Value = "CHI TIET PHIEU DIEU CHINH TON KHO";
            worksheet.Range(1, 1, 1, 2).Merge().Style.Font.SetBold().Font.FontSize = 16;

            worksheet.Cell(3, 1).Value = "Ma phieu";
            worksheet.Cell(3, 2).Value = stockAdjustment.AdjustmentNo;
            worksheet.Cell(4, 1).Value = "Trang thai";
            worksheet.Cell(4, 2).Value = stockAdjustment.Status;
            worksheet.Cell(5, 1).Value = "Ngay tao";
            worksheet.Cell(5, 2).Value = stockAdjustment.CreatedDate;
            worksheet.Cell(5, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            worksheet.Cell(6, 1).Value = "Nguoi tao";
            worksheet.Cell(6, 2).Value = stockAdjustment.CreatedByUser?.FullName ?? stockAdjustment.CreatedByUser?.Email ?? string.Empty;
            worksheet.Cell(7, 1).Value = "Kho";
            worksheet.Cell(7, 2).Value = stockAdjustment.Warehouse?.WarehouseName ?? string.Empty;
            worksheet.Cell(8, 1).Value = "Vi tri";
            worksheet.Cell(8, 2).Value = stockAdjustment.Location?.LocationCode ?? string.Empty;
            worksheet.Cell(9, 1).Value = "San pham";
            worksheet.Cell(9, 2).Value = stockAdjustment.Product?.ProductName ?? string.Empty;
            worksheet.Cell(10, 1).Value = "SKU";
            worksheet.Cell(10, 2).Value = stockAdjustment.Product?.SKU ?? string.Empty;
            worksheet.Cell(11, 1).Value = "So luong he thong";
            worksheet.Cell(11, 2).Value = stockAdjustment.SystemQty;
            worksheet.Cell(12, 1).Value = "So luong thuc te";
            worksheet.Cell(12, 2).Value = stockAdjustment.ActualQty;
            worksheet.Cell(13, 1).Value = "So luong dieu chinh";
            worksheet.Cell(13, 2).Value = stockAdjustment.AdjustQty;
            worksheet.Cell(14, 1).Value = "Ly do chenh lech";
            worksheet.Cell(14, 2).Value = stockAdjustment.Reason;
            worksheet.Cell(15, 1).Value = "Nguoi duyet";
            worksheet.Cell(15, 2).Value = stockAdjustment.ApprovedByUser?.FullName ?? stockAdjustment.ApprovedByUser?.Email ?? string.Empty;
            worksheet.Cell(16, 1).Value = "Thoi gian duyet";
            worksheet.Cell(16, 2).Value = stockAdjustment.ApprovedAt;
            worksheet.Cell(16, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            worksheet.Cell(17, 1).Value = "Ly do tu choi";
            worksheet.Cell(17, 2).Value = stockAdjustment.RejectedReason ?? string.Empty;

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DieuChinhTon_{stockAdjustment.AdjustmentNo}.xlsx");
        }

        public IActionResult Create()
        {
            var denial = DenyIfMissing("stock_adjustment.create");
            if (denial != null)
            {
                return denial;
            }

            LoadReferenceData();
            return View(new StockAdjustment
            {
                AdjustmentNo = $"ADJ-{DateTime.Now:yyyyMMddHHmmss}",
                CreatedDate = DateTime.Now,
                Status = "Pending"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AdjustmentNo,ProductId,WarehouseId,LocationId,AdjustQty,Reason,CreatedDate")] StockAdjustment stockAdjustment)
        {
            var denial = DenyIfMissing("stock_adjustment.create");
            if (denial != null)
            {
                return denial;
            }

            stockAdjustment.Status = "Pending";
            stockAdjustment.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            stockAdjustment.CreatedDate = DateTime.Now;

            await ValidateAdjustmentAsync(stockAdjustment);

            if (!ModelState.IsValid)
            {
                LoadReferenceData(stockAdjustment.WarehouseId, stockAdjustment.LocationId, stockAdjustment.ProductId);
                return View(stockAdjustment);
            }

            _context.StockAdjustments.Add(stockAdjustment);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Da tao phieu dieu chinh o trang thai cho duyet. Ton kho chua thay doi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var denial = DenyIfMissing("stock_adjustment.approve");
            if (denial != null)
            {
                return denial;
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var adjustment = await _context.StockAdjustments.FirstOrDefaultAsync(x => x.Id == id);
                if (adjustment == null)
                {
                    return NotFound();
                }

                if (!string.Equals(adjustment.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] = "Phieu dieu chinh da duoc xu ly truoc do. He thong da chan duyet lap.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                await _inventoryTransactionService.ApplyChangeAsync(
                    adjustment.ProductId,
                    adjustment.WarehouseId,
                    adjustment.LocationId,
                    adjustment.AdjustQty,
                    "StockAdjustmentApprove",
                    adjustment.AdjustmentNo,
                    userId,
                    adjustment.Reason);

                adjustment.Status = "Approved";
                adjustment.ApprovedByUserId = userId;
                adjustment.ApprovedAt = DateTime.Now;
                adjustment.RejectedByUserId = null;
                adjustment.RejectedAt = null;
                adjustment.RejectedReason = null;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                TempData["SuccessMessage"] = "Da duyet phiếu dieu chinh va cap nhat ton kho thanh cong.";
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Phieu vua duoc xu ly boi nguoi khac. He thong da chan duyet lap.";
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string rejectedReason)
        {
            var denial = DenyIfMissing("stock_adjustment.reject");
            if (denial != null)
            {
                return denial;
            }

            if (string.IsNullOrWhiteSpace(rejectedReason))
            {
                TempData["ErrorMessage"] = "Can nhap ly do tu choi phiếu dieu chinh.";
                return RedirectToAction(nameof(Details), new { id });
            }

            try
            {
                var adjustment = await _context.StockAdjustments.FirstOrDefaultAsync(x => x.Id == id);
                if (adjustment == null)
                {
                    return NotFound();
                }

                if (!string.Equals(adjustment.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] = "Phieu dieu chinh da duoc xu ly truoc do.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                adjustment.Status = "Rejected";
                adjustment.RejectedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                adjustment.RejectedAt = DateTime.Now;
                adjustment.RejectedReason = rejectedReason.Trim();

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Da tu choi phiếu dieu chinh. Ton kho khong bi thay doi.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["ErrorMessage"] = "Phieu vua duoc xu ly boi nguoi khac.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task ValidateAdjustmentAsync(StockAdjustment stockAdjustment)
        {
            if (string.IsNullOrWhiteSpace(stockAdjustment.AdjustmentNo))
            {
                ModelState.AddModelError(nameof(stockAdjustment.AdjustmentNo), "Ma phieu dieu chinh khong duoc de trong.");
            }
            else if (await _context.StockAdjustments.AnyAsync(x => x.AdjustmentNo == stockAdjustment.AdjustmentNo && x.Id != stockAdjustment.Id))
            {
                ModelState.AddModelError(nameof(stockAdjustment.AdjustmentNo), "Ma phieu dieu chinh da ton tai.");
            }

            if (stockAdjustment.AdjustQty == 0)
            {
                ModelState.AddModelError(nameof(stockAdjustment.AdjustQty), "So luong dieu chinh phai khac 0.");
            }

            if (string.IsNullOrWhiteSpace(stockAdjustment.Reason))
            {
                ModelState.AddModelError(nameof(stockAdjustment.Reason), "Ly do dieu chinh khong duoc de trong.");
            }

            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == stockAdjustment.ProductId && !p.IsDeleted);
            if (product == null)
            {
                ModelState.AddModelError(nameof(stockAdjustment.ProductId), "San pham dieu chinh khong hop le.");
            }

            var warehouse = await _context.Warehouses
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.Id == stockAdjustment.WarehouseId && !w.IsDeleted);
            if (warehouse == null)
            {
                ModelState.AddModelError(nameof(stockAdjustment.WarehouseId), "Kho dieu chinh khong hop le.");
            }

            var location = await _context.Locations
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == stockAdjustment.LocationId && !l.IsDeleted);
            if (location == null)
            {
                ModelState.AddModelError(nameof(stockAdjustment.LocationId), "Vi tri dieu chinh khong hop le.");
                return;
            }

            if (location.WarehouseId != stockAdjustment.WarehouseId)
            {
                ModelState.AddModelError(nameof(stockAdjustment.LocationId), "Vi tri phai thuoc dung kho duoc chon.");
            }

            stockAdjustment.SystemQty = await _context.Inventories
                .Where(x => x.ProductId == stockAdjustment.ProductId
                    && x.WarehouseId == stockAdjustment.WarehouseId
                    && x.LocationId == stockAdjustment.LocationId)
                .Select(x => (int?)x.Quantity)
                .FirstOrDefaultAsync() ?? 0;
            stockAdjustment.ActualQty = stockAdjustment.SystemQty + stockAdjustment.AdjustQty;
        }

        private void LoadReferenceData(int? warehouseId = null, int? locationId = null, int? productId = null)
        {
            ViewData["LocationId"] = new SelectList(_context.Locations.Where(l => !l.IsDeleted), "Id", "LocationName", locationId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => !p.IsDeleted), "Id", "ProductName", productId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", warehouseId);
        }

        private IActionResult? DenyIfMissing(string permission)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            return _permissionService.HasPermission(User, permission) ? null : Forbid();
        }
    }
}
