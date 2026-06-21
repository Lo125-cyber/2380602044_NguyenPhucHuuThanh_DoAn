using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "WarehouseStaff,Admin")] // Cho phép cả Admin và Nhân viên kho
    public class GoodsIssuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public GoodsIssuesController(ApplicationDbContext context, IInventoryTransactionService inventoryTransactionService)
        {
            _context = context;
            _inventoryTransactionService = inventoryTransactionService;
        }

        // GET: GoodsIssues
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.GoodsIssues
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: GoodsIssues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Product)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Location)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (goodsIssue == null)
            {
                return NotFound();
            }

            return View(goodsIssue);
        }

        public async Task<IActionResult> ExportExcel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Product)
                .Include(g => g.Details!)
                    .ThenInclude(d => d.Location)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (goodsIssue == null)
            {
                return NotFound();
            }

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("PhieuXuat");

            worksheet.Cell(1, 1).Value = "CHI TIET PHIEU XUAT KHO";
            worksheet.Range(1, 1, 1, 6).Merge().Style.Font.SetBold().Font.FontSize = 16;

            worksheet.Cell(3, 1).Value = "Ma phieu";
            worksheet.Cell(3, 2).Value = goodsIssue.IssueNo;
            worksheet.Cell(4, 1).Value = "Kho xuat";
            worksheet.Cell(4, 2).Value = goodsIssue.Warehouse?.WarehouseName ?? string.Empty;
            worksheet.Cell(5, 1).Value = "Ngay xuat";
            worksheet.Cell(5, 2).Value = goodsIssue.IssueDate;
            worksheet.Cell(5, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            worksheet.Cell(6, 1).Value = "Nguoi lap";
            worksheet.Cell(6, 2).Value = goodsIssue.CreatedByUser?.FullName ?? string.Empty;

            WriteHeaderRow(worksheet, 8, "STT", "SKU", "Ten san pham", "Vi tri", "So luong", "Don vi");

            var row = 9;
            var stt = 1;
            foreach (var detail in goodsIssue.Details ?? [])
            {
                worksheet.Cell(row, 1).Value = stt++;
                worksheet.Cell(row, 2).Value = detail.Product?.SKU ?? string.Empty;
                worksheet.Cell(row, 3).Value = string.IsNullOrWhiteSpace(detail.ProductNameSnapshot) ? detail.Product?.ProductName ?? string.Empty : detail.ProductNameSnapshot;
                worksheet.Cell(row, 4).Value = detail.Location?.LocationName ?? string.Empty;
                worksheet.Cell(row, 5).Value = detail.Quantity;
                worksheet.Cell(row, 6).Value = string.IsNullOrWhiteSpace(detail.UnitSnapshot) ? detail.Product?.Unit ?? string.Empty : detail.UnitSnapshot;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"PhieuXuat_{goodsIssue.IssueNo}.xlsx");
        }

        // ==========================================
        // GIAI ĐOẠN 10: XỬ LÝ GET CREATE (NẠP ĐẦY ĐỦ VIEWBUG ĐỘNG)
        // ==========================================
        // GET: GoodsIssues/Create
        public IActionResult Create()
        {
            // 1. Tạo mã gợi ý tự động: PX-YYYYMMDD-XXX
            var todayStr = DateTime.Now.ToString("yyyyMMdd");
            var countToday = _context.GoodsIssues.Count(g => g.IssueNo.StartsWith($"PX-{todayStr}")) + 1;
            ViewBag.SuggestedIssueNo = $"PX-{todayStr}-{countToday.ToString("D3")}";

            // 2. Danh sách kho hàng phục vụ thẻ select box
            ViewBag.WarehouseId = new SelectList(
                _context.Warehouses.Where(w => !w.IsDeleted),
                "Id",
                "WarehouseName"
            );

            // 3. Danh sách sản phẩm (chuyển sang anonymous object để Json.Serialize gọn nhẹ tại View)
            ViewBag.Products = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new {
                    id = p.Id,
                    productName = p.ProductName,
                    sku = p.SKU,
                    unit = p.Unit
                }).ToList();

            // 4. Danh sách vị trí kệ hàng trong kho
            ViewBag.Locations = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new {
                    id = l.Id,
                    locationName = l.LocationName,
                    locationCode = l.LocationCode
                }).ToList();

            return View();
        }

        // ==========================================
        // GIAI ĐOẠN 10: XỬ LÝ POST CREATE (XUẤT KHO & TRỪ TỒN)
        // ==========================================
        // POST: GoodsIssues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoodsIssue goodsIssue)
        {
            // Kiểm tra danh sách chi tiết hàng xuất trống
            if (goodsIssue.Details == null || !goodsIssue.Details.Any())
            {
                ModelState.AddModelError("", "Vui lòng thêm ít nhất một sản phẩm cần xuất kho!");
            }

            if (ModelState.IsValid)
            {
                // Sử dụng Database Transaction để đảm bảo tính toàn vẹn dữ liệu (Nếu lỗi bất kỳ dòng nào sẽ rollback toàn bộ)
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // 1. Gán thông tin người tạo thông qua Claims định danh login
                    goodsIssue.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    goodsIssue.IssueDate = DateTime.Now;

                    _context.GoodsIssues.Add(goodsIssue);
                    await _context.SaveChangesAsync(); // Lưu trước để sinh ra GoodsIssue.Id cho bảng Detail

                    // 2. Duyệt qua từng sản phẩm trong danh sách xuất để xử lý trừ kho
                    foreach (var detail in goodsIssue.Details!)
                    {
                        // Tìm số dư tồn kho hiện tại của mặt hàng tại vị trí kệ đó
                        var inventory = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductId == detail.ProductId &&
                                                      i.WarehouseId == goodsIssue.WarehouseId &&
                                                      i.LocationId == detail.LocationId);

                        // Kiểm tra an toàn: Có hàng trong kho không và số lượng tồn có đủ xuất không
                        if (inventory == null || inventory.Quantity < detail.Quantity)
                        {
                            var prodName = _context.Products.Find(detail.ProductId)?.ProductName ?? "Sản phẩm";
                            var locName = _context.Locations.Find(detail.LocationId)?.LocationName ?? "Kệ";
                            int currentQty = inventory?.Quantity ?? 0;

                            throw new Exception($"Sản phẩm '{prodName}' tại vị trí '{locName}' không đủ số lượng tồn kho để xuất! (Tồn hiện tại: {currentQty}, Yêu cầu xuất: {detail.Quantity})");
                        }

                        await _inventoryTransactionService.ApplyChangeAsync(
                            detail.ProductId,
                            goodsIssue.WarehouseId,
                            detail.LocationId,
                            -detail.Quantity,
                            "GI",
                            goodsIssue.IssueNo,
                            goodsIssue.CreatedByUserId,
                            "Xuat kho tu phieu xuat.");
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync(); // Xác nhận hoàn tất thành công mọi tiến trình

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(); // Hủy bỏ các lệnh DB đã chạy trước đó nếu phát hiện lỗi bất ngờ
                    ModelState.AddModelError("", ex.Message);
                }
            }

            // Nạp lại toàn bộ dữ liệu danh mục khi form gặp lỗi nhập liệu để view không bị crash
            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", goodsIssue.WarehouseId);
            ViewBag.Products = _context.Products.Where(p => !p.IsDeleted).Select(p => new { id = p.Id, productName = p.ProductName, sku = p.SKU, unit = p.Unit }).ToList();
            ViewBag.Locations = _context.Locations.Where(l => !l.IsDeleted).Select(l => new { id = l.Id, locationName = l.LocationName, locationCode = l.LocationCode }).ToList();

            return View(goodsIssue);
        }

        // GET: GoodsIssues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues.FindAsync(id);
            if (goodsIssue == null)
            {
                return NotFound();
            }

            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", goodsIssue.WarehouseId);
            return View(goodsIssue);
        }

        // POST: GoodsIssues/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IssueNo,IssueDate,WarehouseId")] GoodsIssue goodsIssue)
        {
            if (id != goodsIssue.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(goodsIssue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GoodsIssueExists(goodsIssue.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", goodsIssue.WarehouseId);
            return View(goodsIssue);
        }

        // GET: GoodsIssues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsIssue == null)
            {
                return NotFound();
            }

            return View(goodsIssue);
        }

        // POST: GoodsIssues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var goodsIssue = await _context.GoodsIssues.FindAsync(id);
            if (goodsIssue != null)
            {
                _context.GoodsIssues.Remove(goodsIssue);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GoodsIssueExists(int id)
        {
            return _context.GoodsIssues.Any(e => e.Id == id);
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
