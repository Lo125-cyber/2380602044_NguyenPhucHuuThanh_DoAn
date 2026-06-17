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
    public class StockAdjustmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockAdjustmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StockAdjustments
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.StockAdjustments
                    .Include(s => s.Location)
                    .Include(s => s.Product)
                    .Include(s => s.Warehouse)
                    .Where(s =>
                        !s.Product.IsDeleted &&
                        !s.Location.IsDeleted &&
                        !s.Warehouse.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: StockAdjustments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockAdjustment = await _context.StockAdjustments
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockAdjustment == null)
            {
                return NotFound();
            }

            return View(stockAdjustment);
        }

        // GET: StockAdjustments/Create
        public IActionResult Create()
        {
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations
                        .Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName");

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName");

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName");
            return View();
        }

        // POST: StockAdjustments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AdjustmentNo,ProductId,WarehouseId,LocationId,AdjustQty,Reason,CreatedDate")] StockAdjustment stockAdjustment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stockAdjustment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations.Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    stockAdjustment.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    stockAdjustment.ProductId);

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    stockAdjustment.WarehouseId);
            return View(stockAdjustment);
        }

        // GET: StockAdjustments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockAdjustment = await _context.StockAdjustments.FindAsync(id);
            if (stockAdjustment == null)
            {
                return NotFound();
            }
            ViewData["LocationId"] =
                 new SelectList(
                     _context.Locations.Where(l => !l.IsDeleted),
                     "Id",
                     "LocationName",
                     stockAdjustment.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    stockAdjustment.ProductId);

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    stockAdjustment.WarehouseId);
            return View(stockAdjustment);
        }

        // POST: StockAdjustments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdjustmentNo,ProductId,WarehouseId,LocationId,AdjustQty,Reason,CreatedDate")] StockAdjustment stockAdjustment)
        {
            if (id != stockAdjustment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stockAdjustment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockAdjustmentExists(stockAdjustment.Id))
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
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations
                        .Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    stockAdjustment.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    stockAdjustment.ProductId);

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    stockAdjustment.WarehouseId);

            return View(stockAdjustment);
        }

        // GET: StockAdjustments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockAdjustment = await _context.StockAdjustments
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockAdjustment == null)
            {
                return NotFound();
            }

            return View(stockAdjustment);
        }

        // POST: StockAdjustments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stockAdjustment = await _context.StockAdjustments.FindAsync(id);
            if (stockAdjustment != null)
            {
                _context.StockAdjustments.Remove(stockAdjustment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StockAdjustmentExists(int id)
        {
            return _context.StockAdjustments.Any(e => e.Id == id);
        }
    }
}
