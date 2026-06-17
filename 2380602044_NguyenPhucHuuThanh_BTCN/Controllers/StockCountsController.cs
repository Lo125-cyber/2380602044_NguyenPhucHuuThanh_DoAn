using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "WarehouseStaff")]
    public class StockCountsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockCountsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StockCounts
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.StockCounts
                    .Include(s => s.Warehouse)
                    .Where(s => !s.Warehouse.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: StockCounts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockCount = await _context.StockCounts
                .Include(s => s.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockCount == null)
            {
                return NotFound();
            }

            return View(stockCount);
        }

        // GET: StockCounts/Create
        public IActionResult Create()
        {
            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName");

            return View();
        }

        // POST: StockCounts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CountNo,WarehouseId,CountDate")] StockCount stockCount)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stockCount);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    stockCount.WarehouseId);
            return View(stockCount);
        }

        // GET: StockCounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockCount = await _context.StockCounts.FindAsync(id);
            if (stockCount == null)
            {
                return NotFound();
            }
            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    stockCount.WarehouseId);
            return View(stockCount);
        }

        // POST: StockCounts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CountNo,WarehouseId,CountDate")] StockCount stockCount)
        {
            if (id != stockCount.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stockCount);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockCountExists(stockCount.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    stockCount.WarehouseId);
            return View(stockCount);
        }

        // GET: StockCounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockCount = await _context.StockCounts
                .Include(s => s.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockCount == null)
            {
                return NotFound();
            }

            return View(stockCount);
        }

        // POST: StockCounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stockCount = await _context.StockCounts.FindAsync(id);
            if (stockCount != null)
            {
                _context.StockCounts.Remove(stockCount);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StockCountExists(int id)
        {
            return _context.StockCounts.Any(e => e.Id == id);
        }
    }
}
