using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LocationsController : Controller
    {
        private const int PageSize = 10;
        private readonly ApplicationDbContext _context;

        public LocationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
            var locations = await _context.Locations
                .Include(l => l.Warehouse)
                .AsNoTracking()
                .Where(l => !l.IsDeleted)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                locations = locations
                    .Where(l =>
                        SearchTextHelper.ContainsNormalized(l.LocationCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(l.LocationName, searchString) ||
                        SearchTextHelper.ContainsNormalized(l.Warehouse?.WarehouseCode, searchString) ||
                        SearchTextHelper.ContainsNormalized(l.Warehouse?.WarehouseName, searchString))
                    .ToList();
            }

            var sortedLocations = locations
                .OrderBy(l => l.LocationCode)
                .ThenBy(l => l.LocationName)
                .ToList();

            return View(await PaginatedList<Location>.CreateAsync(sortedLocations.AsQueryable(), pageNumber < 1 ? 1 : pageNumber, PageSize));
        }

        [HttpGet]
        public async Task<IActionResult> Autocomplete(string term)
        {
            var locations = await _context.Locations
                .Include(l => l.Warehouse)
                .AsNoTracking()
                .Where(l => !l.IsDeleted)
                .ToListAsync();

            var result = locations
                .Where(l =>
                    SearchTextHelper.ContainsNormalized(l.LocationCode, term) ||
                    SearchTextHelper.ContainsNormalized(l.LocationName, term) ||
                    SearchTextHelper.ContainsNormalized(l.Warehouse?.WarehouseCode, term))
                .Select(l => $"{l.LocationCode} - {l.LocationName}")
                .Distinct()
                .Take(3)
                .ToList();

            return Json(result);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var location = await _context.Locations
                .Include(l => l.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (location == null) return NotFound();

            return View(location);
        }

        public IActionResult Create()
        {
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Location location)
        {
            if (ModelState.IsValid)
            {
                _context.Add(location);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", location.WarehouseId);
            return View(location);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var location = await _context.Locations.FindAsync(id);
            if (location == null || location.IsDeleted) return NotFound();

            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", location.WarehouseId);
            return View(location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Location location)
        {
            if (id != location.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(location);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LocationExists(location.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", location.WarehouseId);
            return View(location);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var location = await _context.Locations
                .Include(l => l.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
            if (location == null) return NotFound();

            return View(location);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location != null)
            {
                location.IsDeleted = true;
                _context.Locations.Update(location);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LocationExists(int id)
        {
            return _context.Locations.Any(e => e.Id == id);
        }
    }
}
