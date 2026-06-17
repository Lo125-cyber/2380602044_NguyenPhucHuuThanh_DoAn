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
    public class GoodsIssueDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GoodsIssueDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: GoodsIssueDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.GoodsIssueDetails
                    .Include(g => g.GoodsIssue)
                    .Include(g => g.Location)
                    .Include(g => g.Product)
                    .Where(g =>
                        !g.Product.IsDeleted &&
                        !g.Location.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: GoodsIssueDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssueDetail = await _context.GoodsIssueDetails
                .Include(g => g.GoodsIssue)
                .Include(g => g.Location)
                .Include(g => g.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsIssueDetail == null)
            {
                return NotFound();
            }

            return View(goodsIssueDetail);
        }

        // GET: GoodsIssueDetails/Create
        public IActionResult Create()
        {
            ViewData["GoodsIssueId"] =
                new SelectList(
                    _context.GoodsIssues,
                    "Id",
                    "IssueNo");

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

        // POST: GoodsIssueDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,GoodsIssueId,ProductId,LocationId,Quantity")] GoodsIssueDetail goodsIssueDetail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(goodsIssueDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GoodsIssueId"] =
                new SelectList(
                    _context.GoodsIssues,
                    "Id",
                    "IssueNo",
                    goodsIssueDetail.GoodsIssueId);

            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations
                        .Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    goodsIssueDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    goodsIssueDetail.ProductId);

            return View(goodsIssueDetail);
        }

        // GET: GoodsIssueDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssueDetail = await _context.GoodsIssueDetails.FindAsync(id);
            if (goodsIssueDetail == null)
            {
                return NotFound();
            }
            ViewData["GoodsIssueId"] =
                 new SelectList(
                     _context.GoodsIssues,
                     "Id",
                     "IssueNo",
                     goodsIssueDetail.GoodsIssueId);

            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations
                        .Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    goodsIssueDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    goodsIssueDetail.ProductId);
            return View(goodsIssueDetail);
        }

        // POST: GoodsIssueDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,GoodsIssueId,ProductId,LocationId,Quantity")] GoodsIssueDetail goodsIssueDetail)
        {
            if (id != goodsIssueDetail.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(goodsIssueDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GoodsIssueDetailExists(goodsIssueDetail.Id))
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
            ViewData["GoodsIssueId"] =
                new SelectList(
                    _context.GoodsIssues,
                    "Id",
                    "IssueNo",
                    goodsIssueDetail.GoodsIssueId);

            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations
                        .Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    goodsIssueDetail.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    goodsIssueDetail.ProductId);
            return View(goodsIssueDetail);
        }

        // GET: GoodsIssueDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var goodsIssueDetail = await _context.GoodsIssueDetails
                .Include(g => g.GoodsIssue)
                .Include(g => g.Location)
                .Include(g => g.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (goodsIssueDetail == null)
            {
                return NotFound();
            }

            return View(goodsIssueDetail);
        }

        // POST: GoodsIssueDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var goodsIssueDetail = await _context.GoodsIssueDetails.FindAsync(id);
            if (goodsIssueDetail != null)
            {
                _context.GoodsIssueDetails.Remove(goodsIssueDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GoodsIssueDetailExists(int id)
        {
            return _context.GoodsIssueDetails.Any(e => e.Id == id);
        }
    }
}
