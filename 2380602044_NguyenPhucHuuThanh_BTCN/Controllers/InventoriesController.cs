using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin,WarehouseStaff,SalesStaff")] // Cả 3 quyền đều được vào tra cứu
    public class InventoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inventories
        public async Task<IActionResult> Index(string searchString)
        {
            var query = _context.Inventories
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(i => i.Product!.ProductName.Contains(searchString) || i.Product.SKU.Contains(searchString));
            }

            return View(await query.ToListAsync());
        }

        // GET: Inventories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var inventory = await _context.Inventories
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inventory == null) return NotFound();

            return View(inventory);
        }

        // ==================== BỔ SUNG CÁC HÀM XỬ LÝ CÒN THIẾU DƯỚI ĐÂY ====================

        // GET: Inventories/Create
        public IActionResult Create()
        {
            // Nạp dữ liệu vào ViewBag để các thẻ <select> ở giao diện hiển thị danh sách lựa chọn
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "WarehouseCode");
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "LocationCode");
            return View();
        }

        // POST: Inventories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,WarehouseId,LocationId,Quantity")] Inventory inventory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inventory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", inventory.ProductId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "WarehouseCode", inventory.WarehouseId);
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "LocationCode", inventory.LocationId);
            return View(inventory);
        }

        // GET: Inventories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory == null) return NotFound();

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", inventory.ProductId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "WarehouseCode", inventory.WarehouseId);
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "LocationCode", inventory.LocationId);
            return View(inventory);
        }

        // POST: Inventories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,WarehouseId,LocationId,Quantity")] Inventory inventory)
        {
            if (id != inventory.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inventory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventoryExists(inventory.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", inventory.ProductId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "WarehouseCode", inventory.WarehouseId);
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "LocationCode", inventory.LocationId);
            return View(inventory);
        }

        // GET: Inventories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var inventory = await _context.Inventories
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inventory == null) return NotFound();

            return View(inventory);
        }

        // POST: Inventories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory != null)
            {
                _context.Inventories.Remove(inventory);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InventoryExists(int id)
        {
            return _context.Inventories.Any(e => e.Id == id);
        }
    }
}