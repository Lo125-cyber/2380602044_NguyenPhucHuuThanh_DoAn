using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "WarehouseStaff,Admin")]
    public class TransferOrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransferOrdersController(ApplicationDbContext context)
        {
            _context = context;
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
                        sourceInv.Quantity -= detail.Quantity;

                        // Lưu lịch sử xuất điều chuyển (Lấy LocationId từ bản ghi tồn kho nguồn)
                        _context.InventoryTransactions.Add(new InventoryTransaction
                        {
                            ProductId = detail.ProductId,
                            WarehouseId = transferOrder.SourceWarehouseId,
                            LocationId = sourceInv.LocationId, // Lấy kế thừa từ dòng tồn kho gốc
                            TransactionType = "TR_OUT",
                            ReferenceNo = transferOrder.TransferNo,
                            Quantity = -detail.Quantity,
                            TransactionDate = DateTime.Now
                        });

                        // --- 2. CỘNG TỒN KHO ĐÍCH ---
                        // Tìm bản ghi tồn kho của sản phẩm tại Kho đích
                        var destInv = await _context.Inventories
                            .FirstOrDefaultAsync(i => i.ProductId == detail.ProductId &&
                                                      i.WarehouseId == transferOrder.DestinationWarehouseId);

                        if (destInv == null)
                        {
                            // Nếu kho đích chưa từng tồn tại sản phẩm này, lấy đại diện LocationId từ kho nguồn sang
                            destInv = new Inventory
                            {
                                ProductId = detail.ProductId,
                                WarehouseId = transferOrder.DestinationWarehouseId,
                                LocationId = sourceInv.LocationId,
                                Quantity = detail.Quantity
                            };
                            _context.Inventories.Add(destInv);
                        }
                        else
                        {
                            destInv.Quantity += detail.Quantity;
                        }

                        // Lưu lịch sử nhập điều chuyển
                        _context.InventoryTransactions.Add(new InventoryTransaction
                        {
                            ProductId = detail.ProductId,
                            WarehouseId = transferOrder.DestinationWarehouseId,
                            LocationId = destInv.LocationId,
                            TransactionType = "TR_IN",
                            ReferenceNo = transferOrder.TransferNo,
                            Quantity = detail.Quantity,
                            TransactionDate = DateTime.Now
                        });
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
    }
}