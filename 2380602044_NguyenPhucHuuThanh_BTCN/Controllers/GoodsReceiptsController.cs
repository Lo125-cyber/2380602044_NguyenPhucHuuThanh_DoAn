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
    public class GoodsReceiptsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoodsReceiptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GoodsReceipts
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.GoodsReceipts.Include(g => g.CreatedByUser).Include(g => g.Warehouse);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: GoodsReceipts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsReceipt = await _context.GoodsReceipts
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsReceipt == null)
            {
                return NotFound();
            }

            return View(goodsReceipt);
        }

        // GET: GoodsReceipts/Create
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

        // POST: GoodsReceipts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ReceiptNo,ReceiptDate,WarehouseId,CreatedByUserId")] GoodsReceipt goodsReceipt)
        {
            if (ModelState.IsValid)
            {
                _context.Add(goodsReceipt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    goodsReceipt.WarehouseId);

            return View(goodsReceipt);
            return View(goodsReceipt);
        }

        // GET: GoodsReceipts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsReceipt = await _context.GoodsReceipts.FindAsync(id);
            if (goodsReceipt == null)
            {
                return NotFound();
            }
            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    goodsReceipt.WarehouseId);

            return View(goodsReceipt);
            return View(goodsReceipt);
        }

        // POST: GoodsReceipts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ReceiptNo,ReceiptDate,WarehouseId,CreatedByUserId")] GoodsReceipt goodsReceipt)
        {
            if (id != goodsReceipt.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(goodsReceipt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GoodsReceiptExists(goodsReceipt.Id))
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
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    goodsReceipt.WarehouseId);

            return View(goodsReceipt);
            return View(goodsReceipt);
        }

        // GET: GoodsReceipts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsReceipt = await _context.GoodsReceipts
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsReceipt == null)
            {
                return NotFound();
            }

            return View(goodsReceipt);
        }

        // POST: GoodsReceipts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var goodsReceipt = await _context.GoodsReceipts.FindAsync(id);
            if (goodsReceipt != null)
            {
                _context.GoodsReceipts.Remove(goodsReceipt);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GoodsReceiptExists(int id)
        {
            return _context.GoodsReceipts.Any(e => e.Id == id);
        }
    }
}
