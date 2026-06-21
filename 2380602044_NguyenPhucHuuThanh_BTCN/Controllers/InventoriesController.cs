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

        public async Task<IActionResult> Index(string? searchString, string? term, int pageNumber = 1)
        {
            searchString = string.IsNullOrWhiteSpace(searchString) ? term : searchString;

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

            return View(await PaginatedList<Inventory>.CreateAsync(sortedItems, pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(new { keywords = Array.Empty<string>(), products = Array.Empty<object>() });
            }

            var suggestions = await _context.Inventories
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .Include(i => i.Location)
                .AsNoTracking()
                .ToListAsync();

            var matchedItems = suggestions
                .Where(i =>
                    SearchTextHelper.ContainsNormalized(i.Product?.ProductName, term) ||
                    SearchTextHelper.ContainsNormalized(i.Product?.SKU, term) ||
                    SearchTextHelper.ContainsNormalized(i.Location?.LocationCode, term) ||
                    SearchTextHelper.ContainsNormalized(i.Location?.LocationName, term) ||
                    SearchTextHelper.ContainsNormalized(i.Warehouse?.WarehouseCode, term) ||
                    SearchTextHelper.ContainsNormalized(i.Warehouse?.WarehouseName, term))
                .ToList();

            var keywords = matchedItems
                .SelectMany(i => new[]
                {
                    i.Product?.ProductName,
                    i.Product?.SKU,
                    i.Warehouse?.WarehouseName,
                    i.Location?.LocationName
                })
                .Where(x => SearchTextHelper.ContainsNormalized(x, term))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .Take(3)
                .ToList();

            var products = matchedItems
                .Where(i => i.Product != null)
                .GroupBy(i => i.ProductId)
                .Select(group =>
                {
                    var first = group.First();
                    return new
                    {
                        label = first.Product!.ProductName,
                        searchValue = first.Product.ProductName,
                        subLabel = $"{first.Product.SKU} • {first.Warehouse?.WarehouseName} • {first.Location?.LocationName}"
                    };
                })
                .Take(5)
                .ToList();

            return Json(new { keywords, products });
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
            TempData["ErrorMessage"] = "Khong duoc tao ton kho thu cong. Hay su dung phieu nhap, phieu xuat, kiem ke hoac dieu chinh kho.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,WarehouseId,LocationId,Quantity")] Inventory inventory)
        {
            TempData["ErrorMessage"] = "Khong duoc cap nhat ton kho truc tiep.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            TempData["ErrorMessage"] = "Khong duoc sua ton kho truc tiep.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,WarehouseId,LocationId,Quantity")] Inventory inventory)
        {
            TempData["ErrorMessage"] = "Khong duoc sua ton kho truc tiep.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            TempData["ErrorMessage"] = "Khong duoc xoa ton kho truc tiep.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            TempData["ErrorMessage"] = "Khong duoc xoa ton kho truc tiep.";
            return RedirectToAction(nameof(Index));
        }

        private bool InventoryExists(int id)
        {
            return _context.Inventories.Any(e => e.Id == id);
        }
    }
}
