using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    // Cả Admin và Nhân viên kho đều có quyền thực hiện nghiệp vụ này
    [Authorize(Roles = "Admin,WarehouseStaff")]
    public class GoodsReceiptsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoodsReceiptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: GoodsReceipts (Danh sách phiếu nhập)
        public async Task<IActionResult> Index()
        {
            var receipts = await _context.GoodsReceipts
                .Include(g => g.Warehouse)
                .Include(g => g.CreatedByUser)
                .OrderByDescending(g => g.ReceiptDate)
                .ToListAsync();

            return View(receipts);
        }

        // 2. GET: GoodsReceipts/Details/5 (Chi tiết phiếu nhập kho)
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

        // 3. GET: GoodsReceipts/Create (Giao diện tạo phiếu nhập)
        public IActionResult Create()
        {
            ViewBag.SuggestedReceiptNo = $"GR-{DateTime.Now:yyyyMMdd-HHmm}";

            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");

            // SỬA Ở ĐÂY: Dùng .Select() để chỉ lấy những trường cần thiết
            // Điều này loại bỏ hoàn toàn các Navigation Property gây lỗi vòng lặp
            ViewBag.Products = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new {
                    id = p.Id,
                    productName = p.ProductName,
                    sku = p.SKU
                })
                .ToList();

            ViewBag.Locations = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new {
                    id = l.Id,
                    locationName = l.LocationName,
                    locationCode = l.LocationCode
                })
                .ToList();

            return View();
        }

        // 4. POST: GoodsReceipts/Create (Xử lý nghiệp vụ lõi)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoodsReceipt goodsReceipt)
        {
            // Lấy ID của người dùng đang đăng nhập hệ thống
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            goodsReceipt.CreatedByUserId = userId;
            goodsReceipt.ReceiptDate = DateTime.Now;

            if (goodsReceipt.Details == null || !goodsReceipt.Details.Any())
            {
                ModelState.AddModelError("", "❌ Phiếu nhập kho phải có ít nhất một mặt hàng!");
            }

            if (ModelState.IsValid)
            {
                // BẮT ĐẦU TRANSACTION: Đảm bảo tất cả cùng thành công hoặc cùng thất bại
                using var dbTransaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Bước 1: Lưu thông tin phiếu nhập chính (Master) và chi tiết (Details)
                    _context.Add(goodsReceipt);
                    await _context.SaveChangesAsync(); // Lưu trước để sinh ra GoodsReceipt.Id cho Details

                    // Bước 2: Duyệt từng mặt hàng để cập nhật Tồn kho và ghi Nhật ký giao dịch
                    foreach (var detail in goodsReceipt.Details!)
                    {
                        // 2.1 Cập nhật số lượng tồn kho (Bảng Inventory)
                        var inventory = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductId == detail.ProductId
                                                   && i.WarehouseId == goodsReceipt.WarehouseId
                                                   && i.LocationId == detail.LocationId);

                        if (inventory == null)
                        {
                            // Nếu vị trí này trong kho chưa từng có sản phẩm này -> Tạo mới dòng tồn kho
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
                            // Nếu đã có tồn kho -> Cộng dồn số lượng nhập mới vào
                            inventory.Quantity += detail.Quantity;
                            _context.Inventories.Update(inventory);
                        }

                        // 2.2 Ghi lịch sử biến động kho (Bảng InventoryTransaction)
                        var transaction = new InventoryTransaction
                        {
                            ProductId = detail.ProductId,
                            WarehouseId = goodsReceipt.WarehouseId,
                            LocationId = detail.LocationId,
                            TransactionType = "Receipt", // Loại giao dịch: Nhập kho
                            ReferenceNo = goodsReceipt.ReceiptNo,
                            Quantity = detail.Quantity,
                            TransactionDate = DateTime.Now
                        };
                        _context.InventoryTransactions.Add(transaction);
                    }

                    // Lưu toàn bộ thay đổi của Inventory và InventoryTransaction xuống DB
                    await _context.SaveChangesAsync();

                    // Xác nhận transaction hoàn tất thành công hoàn toàn
                    await dbTransaction.CommitAsync();

                    TempData["SuccessMessage"] = $"🎉 Đã nhập kho thành công phiếu {goodsReceipt.ReceiptNo} và cập nhật số lượng tồn!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Nếu có bất kỳ lỗi gì xảy ra (mất điện, lỗi SQL...), hủy bỏ mọi tác vụ đã làm phía trên
                    await dbTransaction.RollbackAsync();
                    ModelState.AddModelError("", $"❌ Đã xảy ra lỗi hệ thống: {ex.Message}. Vui lòng thử lại!");
                }
            }

            // Nếu dữ liệu không hợp lệ, nạp lại Dropdown cho View hiển thị lỗi
            ViewBag.WarehouseId = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", goodsReceipt.WarehouseId);
            ViewBag.Products = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new {
                    id = p.Id,
                    productName = p.ProductName,
                    sku = p.SKU
                })
                .ToList();

            ViewBag.Locations = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new {
                    id = l.Id,
                    locationName = l.LocationName,
                    locationCode = l.LocationCode
                })
                .ToList();

            return View(goodsReceipt);
        }
    }
}