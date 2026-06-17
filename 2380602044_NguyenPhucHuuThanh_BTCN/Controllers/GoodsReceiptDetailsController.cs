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
    public class GoodsReceiptDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoodsReceiptDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GoodsReceiptDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.GoodsReceiptDetails
                    .Include(g => g.GoodsReceipt)
                    .Include(g => g.Location)
                    .Include(g => g.Product)
                    .Where(g =>
                        !g.Product.IsDeleted &&
                        !g.Location.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: GoodsReceiptDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsReceiptDetail = await _context.GoodsReceiptDetails
                .Include(g => g.GoodsReceipt)
                .Include(g => g.Location)
                .Include(g => g.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsReceiptDetail == null)
            {
                return NotFound();
            }

            return View(goodsReceiptDetail);
        }

        // GET: GoodsReceiptDetails/Create
        public IActionResult Create()
        {
            ViewData["GoodsReceiptId"] =
                new SelectList(
                    _context.GoodsReceipts,
                    "Id",
                    "ReceiptNo");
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
            return View();
        }

        // POST: GoodsReceiptDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GoodsReceiptId,ProductId,LocationId,Quantity")] GoodsReceiptDetail goodsReceiptDetail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(goodsReceiptDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] =
    new SelectList(
        _context.Locations
            .Where(l => !l.IsDeleted),
        "Id",
        "LocationName",
        goodsReceiptDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    goodsReceiptDetail.ProductId);

            ViewData["GoodsReceiptId"] =
                new SelectList(
                    _context.GoodsReceipts,
                    "Id",
                    "ReceiptNo",
                    goodsReceiptDetail.GoodsReceiptId);
            return View(goodsReceiptDetail);
        }

        // GET: GoodsReceiptDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsReceiptDetail = await _context.GoodsReceiptDetails.FindAsync(id);
            if (goodsReceiptDetail == null)
            {
                return NotFound();
            }
            ViewData["GoodsReceiptId"] = new SelectList(_context.GoodsReceipts, "Id", "ReceiptNo", goodsReceiptDetail.GoodsReceiptId);
            ViewData["LocationId"] =
                 new SelectList(
                     _context.Locations
                         .Where(l => !l.IsDeleted),
                     "Id",
                     "LocationName",
                     goodsReceiptDetail.LocationId);
            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    goodsReceiptDetail.ProductId);
            return View(goodsReceiptDetail);
        }

        // POST: GoodsReceiptDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GoodsReceiptId,ProductId,LocationId,Quantity")] GoodsReceiptDetail goodsReceiptDetail)
        {
            if (id != goodsReceiptDetail.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(goodsReceiptDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GoodsReceiptDetailExists(goodsReceiptDetail.Id))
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
            ViewData["GoodsReceiptId"] =
                new SelectList(
                    _context.GoodsReceipts,
                    "Id",
                    "ReceiptNo",
                    goodsReceiptDetail.GoodsReceiptId);
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations
                        .Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    goodsReceiptDetail.LocationId);
            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    goodsReceiptDetail.ProductId);
            return View(goodsReceiptDetail);
        }

        // GET: GoodsReceiptDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsReceiptDetail = await _context.GoodsReceiptDetails
                .Include(g => g.GoodsReceipt)
                .Include(g => g.Location)
                .Include(g => g.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsReceiptDetail == null)
            {
                return NotFound();
            }

            return View(goodsReceiptDetail);
        }

        // POST: GoodsReceiptDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var goodsReceiptDetail = await _context.GoodsReceiptDetails.FindAsync(id);
            if (goodsReceiptDetail != null)
            {
                _context.GoodsReceiptDetails.Remove(goodsReceiptDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GoodsReceiptDetailExists(int id)
        {
            return _context.GoodsReceiptDetails.Any(e => e.Id == id);
        }
    }
}
