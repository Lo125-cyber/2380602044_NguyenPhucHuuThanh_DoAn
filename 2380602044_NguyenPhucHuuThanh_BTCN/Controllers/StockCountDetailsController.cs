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
    public class StockCountDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockCountDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: StockCountDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.StockCountDetails
                    .Include(s => s.Location)
                    .Include(s => s.Product)
                    .Include(s => s.StockCount)
                    .Where(s =>
                        !s.Product.IsDeleted &&
                        !s.Location.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: StockCountDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockCountDetail = await _context.StockCountDetails
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.StockCount)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockCountDetail == null)
            {
                return NotFound();
            }

            return View(stockCountDetail);
        }

        // GET: StockCountDetails/Create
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

            ViewData["StockCountId"] =
                new SelectList(
                    _context.StockCounts,
                    "Id",
                    "CountNo");
            return View();
        }

        // POST: StockCountDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StockCountId,ProductId,LocationId,SystemQty,ActualQty,Difference")] StockCountDetail stockCountDetail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(stockCountDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] =
                 new SelectList(
                     _context.Locations.Where(l => !l.IsDeleted),
                     "Id",
                     "LocationName",
                     stockCountDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    stockCountDetail.ProductId);

            ViewData["StockCountId"] =
                new SelectList(
                    _context.StockCounts,
                    "Id",
                    "CountNo",
                    stockCountDetail.StockCountId);
            return View(stockCountDetail);
        }

        // GET: StockCountDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockCountDetail = await _context.StockCountDetails.FindAsync(id);
            if (stockCountDetail == null)
            {
                return NotFound();
            }
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations.Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    stockCountDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    stockCountDetail.ProductId);

            ViewData["StockCountId"] =
                new SelectList(
                    _context.StockCounts,
                    "Id",
                    "CountNo",
                    stockCountDetail.StockCountId);
            return View(stockCountDetail);
        }

        // POST: StockCountDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StockCountId,ProductId,LocationId,SystemQty,ActualQty,Difference")] StockCountDetail stockCountDetail)
        {
            if (id != stockCountDetail.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stockCountDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockCountDetailExists(stockCountDetail.Id))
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
                    _context.Locations.Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    stockCountDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    stockCountDetail.ProductId);

            ViewData["StockCountId"] =
                new SelectList(
                    _context.StockCounts,
                    "Id",
                    "CountNo",
                    stockCountDetail.StockCountId);
            return View(stockCountDetail);
        }

        // GET: StockCountDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockCountDetail = await _context.StockCountDetails
                .Include(s => s.Location)
                .Include(s => s.Product)
                .Include(s => s.StockCount)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stockCountDetail == null)
            {
                return NotFound();
            }

            return View(stockCountDetail);
        }

        // POST: StockCountDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stockCountDetail = await _context.StockCountDetails.FindAsync(id);
            if (stockCountDetail != null)
            {
                _context.StockCountDetails.Remove(stockCountDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StockCountDetailExists(int id)
        {
            return _context.StockCountDetails.Any(e => e.Id == id);
        }
    }
}
