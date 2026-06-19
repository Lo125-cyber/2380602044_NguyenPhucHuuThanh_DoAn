using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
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

        public GoodsReceiptsController(ApplicationDbContext context)
        {
            _context = context;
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

            return View(await PaginatedList<GoodsReceipt>.CreateAsync(receipts.AsQueryable(), pageNumber < 1 ? 1 : pageNumber, PageSize));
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
                        var inventory = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductId == detail.ProductId
                                                   && i.WarehouseId == goodsReceipt.WarehouseId
                                                   && i.LocationId == detail.LocationId);

                        if (inventory == null)
                        {
                            inventory = new Inventory
                            {
                                ProductId = detail.ProductId,
                                WarehouseId = goodsReceipt.WarehouseId,
                                LocationId = detail.LocationId,
                                Quantity = detail.Quantity
                            };
                            _context.Inventories.Add(inventory);
                        }
                        else
                        {
                            inventory.Quantity += detail.Quantity;
                            _context.Inventories.Update(inventory);
                        }

                        var transaction = new InventoryTransaction
                        {
                            ProductId = detail.ProductId,
                            WarehouseId = goodsReceipt.WarehouseId,
                            LocationId = detail.LocationId,
                            TransactionType = "Receipt",
                            ReferenceNo = goodsReceipt.ReceiptNo,
                            Quantity = detail.Quantity,
                            TransactionDate = DateTime.Now
                        };
                        _context.InventoryTransactions.Add(transaction);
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
    }
}
