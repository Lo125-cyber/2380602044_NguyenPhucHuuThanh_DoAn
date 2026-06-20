using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductCategoriesController : Controller
    {
        private const int PageSize = 10;
        private readonly ApplicationDbContext _context;

        public ProductCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
            var categories = await _context.ProductCategories
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                categories = categories
                    .Where(c =>
                        SearchTextHelper.ContainsNormalized(c.CategoryCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(c.CategoryName, searchString) ||
                        SearchTextHelper.ContainsNormalized(c.Description, searchString))
                    .ToList();
            }

            var sortedCategories = categories
                .OrderBy(c => c.CategoryCode)
                .ThenBy(c => c.CategoryName)
                .ToList();

            return View(await PaginatedList<ProductCategory>.CreateAsync(sortedCategories.AsQueryable(), pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string term)
        {
            var categories = await _context.ProductCategories
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var result = categories
                .Where(c =>
                    SearchTextHelper.ContainsNormalized(c.CategoryCode, term) ||
                    SearchTextHelper.ContainsNormalized(c.CategoryName, term))
                .Select(c => $"{c.CategoryCode} - {c.CategoryName}")
                .Distinct()
                .Take(3)
                .ToList();

            return Json(result);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var productCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (productCategory == null) return NotFound();

            return View(productCategory);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCategory productCategory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(productCategory);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(productCategory);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var productCategory = await _context.ProductCategories.FindAsync(id);
            if (productCategory == null || productCategory.IsDeleted) return NotFound();

            return View(productCategory);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductCategory productCategory)
        {
            if (id != productCategory.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productCategory);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductCategoryExists(productCategory.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(productCategory);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var productCategory = await _context.ProductCategories
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (productCategory == null) return NotFound();

            return View(productCategory);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productCategory = await _context.ProductCategories.FindAsync(id);
            if (productCategory != null)
            {
                productCategory.IsDeleted = true;
                _context.ProductCategories.Update(productCategory);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProductCategoryExists(int id)
        {
            return _context.ProductCategories.Any(e => e.Id == id);
        }
    }
}
