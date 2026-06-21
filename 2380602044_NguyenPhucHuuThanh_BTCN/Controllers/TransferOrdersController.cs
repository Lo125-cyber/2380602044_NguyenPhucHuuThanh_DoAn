using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "WarehouseStaff,Admin")]
    public class TransferOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IInventoryTransactionService _inventoryTransactionService;

        public TransferOrdersController(ApplicationDbContext context, IInventoryTransactionService inventoryTransactionService)
        {
            _context = context;
            _inventoryTransactionService = inventoryTransactionService;
        }

        // GET: TransferOrders
        public async Task<IActionResult> Index()
        {
            var list = _context.TransferOrders
                .Include(t => t.SourceWarehouse)
                .Include(t => t.DestinationWarehouse);
            return View(await list.ToListAsync());
        }

        // GET: TransferOrders/Create
        public IActionResult Create()
        {
            // Tạo mã phiếu gợi ý: DC-YYYYMMDD-XXX
            var todayStr = DateTime.Now.ToString("yyyyMMdd");
            var countToday = _context.TransferOrders.Count(t => t.TransferNo.StartsWith($"DC-{todayStr}")) + 1;
            ViewBag.SuggestedTransferNo = $"DC-{todayStr}-{countToday.ToString("D3")}";

            // Danh sách kho đi và kho đến
            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");

            // Danh sách sản phẩm chuyển qua JSON cho JS render
            ViewBag.Products = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new { id = p.Id, productName = p.ProductName, sku = p.SKU })
                .ToList();

            return View();
        }

        // POST: TransferOrders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransferOrder transferOrder)
        {
            if (transferOrder.SourceWarehouseId == transferOrder.DestinationWarehouseId)
            {
                ModelState.AddModelError("", "Kho đích không được trùng với Kho nguồn!");
            }

            if (transferOrder.Details == null || !transferOrder.Details.Any())
            {
                ModelState.AddModelError("", "Vui lòng thêm ít nhất một sản phẩm cần điều chuyển!");
            }

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    transferOrder.CreatedDate = DateTime.Now;
                    transferOrder.Status = "Completed";

                    _context.TransferOrders.Add(transferOrder);
                    await _context.SaveChangesAsync(); // Lưu để lấy Id cho TransferOrder

                    foreach (var detail in transferOrder.Details!)
                    {
                        // --- 1. TRỪ TỒN KHO NGUỒN ---
                        // Tìm bản ghi tồn kho của sản phẩm tại Kho nguồn (Bỏ qua điều kiện LocationId)
                        var sourceInv = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductId == detail.ProductId &&
                                                      i.WarehouseId == transferOrder.SourceWarehouseId);

                        if (sourceInv == null || sourceInv.Quantity < detail.Quantity)
                        {
                            var prodName = _context.Products.Find(detail.ProductId)?.ProductName ?? "Sản phẩm";
                            throw new Exception($"Sản phẩm '{prodName}' tại kho nguồn không đủ số lượng tồn để điều chuyển!");
                        }
                        await _inventoryTransactionService.ApplyChangeAsync(
                            detail.ProductId,
                            transferOrder.SourceWarehouseId,
                            sourceInv.LocationId,
                            -detail.Quantity,
                            "TR_OUT",
                            transferOrder.TransferNo,
                            User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier),
                            "Dieu chuyen kho - xuat kho nguon.");

                        // --- 2. CỘNG TỒN KHO ĐÍCH ---
                        // Tìm bản ghi tồn kho của sản phẩm tại Kho đích
                        var destInv = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductId == detail.ProductId &&
                                                      i.WarehouseId == transferOrder.DestinationWarehouseId);

                        var destinationLocationId = destInv?.LocationId ?? sourceInv.LocationId;
                        await _inventoryTransactionService.ApplyChangeAsync(
                            detail.ProductId,
                            transferOrder.DestinationWarehouseId,
                            destinationLocationId,
                            detail.Quantity,
                            "TR_IN",
                            transferOrder.TransferNo,
                            User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier),
                            "Dieu chuyen kho - nhap kho dich.");
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", ex.Message);
                }
            }

            // Nạp lại dữ liệu select list nếu xảy ra lỗi nhập liệu
            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");
            ViewBag.Products = _context.Products.Where(p => !p.IsDeleted).Select(p => new { id = p.Id, productName = p.ProductName, sku = p.SKU }).ToList();
            return View(transferOrder);
        }

        // GET: TransferOrders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transferOrder = await _context.TransferOrders
                .Include(t => t.SourceWarehouse)
                .Include(t => t.DestinationWarehouse)
                .Include(t => t.Details!) // Nạp danh sách mảng con Detail
                    .ThenInclude(d => d.Product) // Nạp thực thể Product để lấy Name, SKU
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transferOrder == null)
            {
                return NotFound();
            }

            return View(transferOrder);
        }

        public async Task<IActionResult> ExportExcel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transferOrder = await _context.TransferOrders
                .Include(t => t.SourceWarehouse)
                .Include(t => t.DestinationWarehouse)
                .Include(t => t.Details!)
                    .ThenInclude(d => d.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transferOrder == null)
            {
                return NotFound();
            }

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("DieuChuyenKho");

            worksheet.Cell(1, 1).Value = "CHI TIET PHIEU DIEU CHUYEN KHO";
            worksheet.Range(1, 1, 1, 5).Merge().Style.Font.SetBold().Font.FontSize = 16;

            worksheet.Cell(3, 1).Value = "Ma phieu";
            worksheet.Cell(3, 2).Value = transferOrder.TransferNo;
            worksheet.Cell(4, 1).Value = "Kho nguon";
            worksheet.Cell(4, 2).Value = transferOrder.SourceWarehouse?.WarehouseName ?? string.Empty;
            worksheet.Cell(5, 1).Value = "Kho dich";
            worksheet.Cell(5, 2).Value = transferOrder.DestinationWarehouse?.WarehouseName ?? string.Empty;
            worksheet.Cell(6, 1).Value = "Ngay tao";
            worksheet.Cell(6, 2).Value = transferOrder.CreatedDate;
            worksheet.Cell(6, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            worksheet.Cell(7, 1).Value = "Trang thai";
            worksheet.Cell(7, 2).Value = transferOrder.Status;

            WriteHeaderRow(worksheet, 9, "STT", "SKU", "Ten san pham", "So luong", "Don vi");

            var row = 10;
            var stt = 1;
            foreach (var detail in transferOrder.Details ?? [])
            {
                worksheet.Cell(row, 1).Value = stt++;
                worksheet.Cell(row, 2).Value = detail.Product?.SKU ?? string.Empty;
                worksheet.Cell(row, 3).Value = detail.Product?.ProductName ?? string.Empty;
                worksheet.Cell(row, 4).Value = detail.Quantity;
                worksheet.Cell(row, 5).Value = detail.Product?.Unit ?? string.Empty;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"DieuChuyenKho_{transferOrder.TransferNo}.xlsx");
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
