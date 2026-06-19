using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin,WarehouseStaff,SalesStaff")]
    public class InventoriesController : Controller
    {
        private const int PageSize = 10;
        private readonly ApplicationDbContext _context;

        public InventoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
            var query = _context.Inventories
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .AsNoTracking();

            var items = await query.ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                items = items
                    .Where(i =>
                        SearchTextHelper.ContainsNormalized(i.Product?.ProductName, searchString) ||
                        SearchTextHelper.ContainsNormalized(i.Product?.SKU, searchString) ||
                        SearchTextHelper.ContainsNormalized(i.Location?.LocationCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(i.Location?.LocationName, searchString) ||
                        SearchTextHelper.ContainsNormalized(i.Warehouse?.WarehouseCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(i.Warehouse?.WarehouseName, searchString))
                    .ToList();
            }

            var sortedItems = items
                .OrderBy(i => i.Product?.ProductName)
                .ThenBy(i => i.Product?.SKU)
                .ToList();

            return View(await PaginatedList<Inventory>.CreateAsync(sortedItems.AsQueryable(), pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string term)
        {
            var suggestions = await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .Include(i => i.Location)
                .AsNoTracking()
                .ToListAsync();

            var result = suggestions
                .Where(i =>
                    SearchTextHelper.ContainsNormalized(i.Product?.ProductName, term) ||
                    SearchTextHelper.ContainsNormalized(i.Product?.SKU, term) ||
                    SearchTextHelper.ContainsNormalized(i.Location?.LocationCode, term) ||
                    SearchTextHelper.ContainsNormalized(i.Warehouse?.WarehouseCode, term))
                .Select(i => i.Product?.ProductName ?? i.Product?.SKU ?? string.Empty)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .Take(3)
                .ToList();

            return Json(result);
        }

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

        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName");
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "WarehouseCode");
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "LocationCode");
            return View();
        }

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
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", inventory.ProductId);
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses, "Id", "WarehouseCode", inventory.WarehouseId);
            ViewData["LocationId"] = new SelectList(_context.Locations, "Id", "LocationCode", inventory.LocationId);
            return View(inventory);
        }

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
