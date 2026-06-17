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
    public class GoodsIssuesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoodsIssuesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GoodsIssues
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.GoodsIssues.Include(g => g.CreatedByUser).Include(g => g.Warehouse);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: GoodsIssues/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsIssue == null)
            {
                return NotFound();
            }

            return View(goodsIssue);
        }

        // GET: GoodsIssues/Create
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

        // POST: GoodsIssues/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
        [Bind("Id,IssueNo,IssueDate,WarehouseId")]
        GoodsIssue goodsIssue)
        {
            if (ModelState.IsValid)
            {
                _context.Add(goodsIssue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    goodsIssue.WarehouseId);

            return View(goodsIssue);
        }

        // GET: GoodsIssues/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues.FindAsync(id);
            if (goodsIssue == null)
            {
                return NotFound();
            }

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses
                        .Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    goodsIssue.WarehouseId);
            return View(goodsIssue);
        }

        // POST: GoodsIssues/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IssueNo,IssueDate,WarehouseId")] GoodsIssue goodsIssue)
        {
            if (id != goodsIssue.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(goodsIssue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GoodsIssueExists(goodsIssue.Id))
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
                    goodsIssue.WarehouseId);

            return View(goodsIssue);
            return View(goodsIssue);
        }

        // GET: GoodsIssues/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssue = await _context.GoodsIssues
                .Include(g => g.CreatedByUser)
                .Include(g => g.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsIssue == null)
            {
                return NotFound();
            }

            return View(goodsIssue);
        }

        // POST: GoodsIssues/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var goodsIssue = await _context.GoodsIssues.FindAsync(id);
            if (goodsIssue != null)
            {
                _context.GoodsIssues.Remove(goodsIssue);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GoodsIssueExists(int id)
        {
            return _context.GoodsIssues.Any(e => e.Id == id);
        }
    }
}
