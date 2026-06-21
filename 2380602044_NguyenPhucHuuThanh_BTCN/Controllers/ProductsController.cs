using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin,WarehouseStaff,SalesStaff")]
    public class ProductsController : Controller
    {
        private const int PageSize = 10;
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, string? term, int pageNumber = 1)
        {
            searchString = string.IsNullOrWhiteSpace(searchString) ? term : searchString;

            var products = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                products = products
                    .Where(p =>
                        SearchTextHelper.ContainsNormalized(p.SKU, searchString) ||
                        SearchTextHelper.ContainsNormalized(p.ProductName, searchString) ||
                        SearchTextHelper.ContainsNormalized(p.Category?.CategoryCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(p.Category?.CategoryName, searchString) ||
                        SearchTextHelper.ContainsNormalized(p.Description, searchString))
                    .ToList();
            }

            var sortedProducts = products
                .OrderBy(p => p.ProductName)
                .ThenBy(p => p.SKU)
                .ToList();

            return View(await PaginatedList<Product>.CreateAsync(sortedProducts, pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(new { keywords = Array.Empty<string>(), products = Array.Empty<object>() });
            }

            var products = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            var matchedProducts = products
                .Where(p =>
                    SearchTextHelper.ContainsNormalized(p.SKU, term) ||
                    SearchTextHelper.ContainsNormalized(p.ProductName, term) ||
                    SearchTextHelper.ContainsNormalized(p.Category?.CategoryCode, term) ||
                    SearchTextHelper.ContainsNormalized(p.Category?.CategoryName, term) ||
                    SearchTextHelper.ContainsNormalized(p.Description, term))
                .ToList();

            var keywords = matchedProducts
                .SelectMany(p => new[]
                {
                    p.ProductName,
                    p.SKU,
                    p.Category?.CategoryName,
                    p.Category?.CategoryCode
                })
                .Where(x => SearchTextHelper.ContainsNormalized(x, term))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .Take(3)
                .ToList();

            var productSuggestions = matchedProducts
                .Select(p => new
                {
                    label = p.ProductName,
                    searchValue = p.ProductName,
                    subLabel = $"{p.SKU} • {p.Category?.CategoryName ?? "Chưa phân loại"}"
                })
                .Take(5)
                .ToList();

            return Json(new { keywords, products = productSuggestions });
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (product == null) return NotFound();

            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.ProductCategories.Where(c => !c.IsDeleted), "Id", "CategoryName");
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(_context.ProductCategories.Where(c => !c.IsDeleted), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null || product.IsDeleted) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.ProductCategories.Where(c => !c.IsDeleted), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == product.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryId"] = new SelectList(_context.ProductCategories.Where(c => !c.IsDeleted), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);

            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                product.IsDeleted = true;
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
