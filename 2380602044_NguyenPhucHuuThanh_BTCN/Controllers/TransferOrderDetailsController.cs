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
    public class TransferOrderDetailsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransferOrderDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TransferOrderDetails
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.TransferOrderDetails
                    .Include(t => t.Product)
                    .Include(t => t.TransferOrder)
                    .Where(t => !t.Product.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: TransferOrderDetails/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transferOrderDetail = await _context.TransferOrderDetails
                .Include(t => t.Product)
                .Include(t => t.TransferOrder)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (transferOrderDetail == null)
            {
                return NotFound();
            }

            return View(transferOrderDetail);
        }

        // GET: TransferOrderDetails/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName");

            ViewData["TransferOrderId"] =
                new SelectList(
                    _context.TransferOrders,
                    "Id",
                    "TransferNo");

            return View();
        }

        // POST: TransferOrderDetails/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TransferOrderId,ProductId,Quantity")] TransferOrderDetail transferOrderDetail)
        {
            if (ModelState.IsValid)
            {
                _context.Add(transferOrderDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    transferOrderDetail.ProductId);

            ViewData["TransferOrderId"] =
                new SelectList(
                    _context.TransferOrders,
                    "Id",
                    "TransferNo",
                    transferOrderDetail.TransferOrderId);
            return View(transferOrderDetail);
        }

        // GET: TransferOrderDetails/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transferOrderDetail = await _context.TransferOrderDetails.FindAsync(id);
            if (transferOrderDetail == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    transferOrderDetail.ProductId);

            ViewData["TransferOrderId"] =
                new SelectList(
                    _context.TransferOrders,
                    "Id",
                    "TransferNo",
                    transferOrderDetail.TransferOrderId);
            return View(transferOrderDetail);
        }

        // POST: TransferOrderDetails/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TransferOrderId,ProductId,Quantity")] TransferOrderDetail transferOrderDetail)
        {
            if (id != transferOrderDetail.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(transferOrderDetail);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TransferOrderDetailExists(transferOrderDetail.Id))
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
            ViewData["ProductId"] =
                new SelectList(
                    _context.Products
                        .Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    transferOrderDetail.ProductId);

            ViewData["TransferOrderId"] =
                new SelectList(
                    _context.TransferOrders,
                    "Id",
                    "TransferNo",
                    transferOrderDetail.TransferOrderId);
            return View(transferOrderDetail);
        }

        // GET: TransferOrderDetails/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var transferOrderDetail = await _context.TransferOrderDetails
                .Include(t => t.Product)
                .Include(t => t.TransferOrder)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (transferOrderDetail == null)
            {
                return NotFound();
            }

            return View(transferOrderDetail);
        }

        // POST: TransferOrderDetails/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var transferOrderDetail = await _context.TransferOrderDetails.FindAsync(id);
            if (transferOrderDetail != null)
            {
                _context.TransferOrderDetails.Remove(transferOrderDetail);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TransferOrderDetailExists(int id)
        {
            return _context.TransferOrderDetails.Any(e => e.Id == id);
        }
    }
}
