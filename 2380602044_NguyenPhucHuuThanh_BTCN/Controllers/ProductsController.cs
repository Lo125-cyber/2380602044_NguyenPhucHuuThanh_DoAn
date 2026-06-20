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

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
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

            return View(await PaginatedList<Product>.CreateAsync(sortedProducts.AsQueryable(), pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string term)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            var result = products
                .Where(p =>
                    SearchTextHelper.ContainsNormalized(p.SKU, term) ||
                    SearchTextHelper.ContainsNormalized(p.ProductName, term) ||
                    SearchTextHelper.ContainsNormalized(p.Category?.CategoryCode, term) ||
                    SearchTextHelper.ContainsNormalized(p.Category?.CategoryName, term))
                .Select(p => $"{p.ProductName} ({p.SKU})")
                .Distinct()
                .Take(3)
                .ToList();

            return Json(result);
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
