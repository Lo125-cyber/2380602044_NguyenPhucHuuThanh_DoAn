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
    public class InventoryTransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryTransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: InventoryTransactions
        public async Task<IActionResult> Index()
        {
            var applicationDbContext =
                _context.InventoryTransactions
                    .Include(i => i.Location)
                    .Include(i => i.Product)
                    .Include(i => i.Warehouse)
                    .Where(i =>
                        !i.Product.IsDeleted &&
                        !i.Location.IsDeleted &&
                        !i.Warehouse.IsDeleted);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: InventoryTransactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryTransaction = await _context.InventoryTransactions
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inventoryTransaction == null)
            {
                return NotFound();
            }

            return View(inventoryTransaction);
        }

        // GET: InventoryTransactions/Create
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

        // POST: InventoryTransactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,WarehouseId,LocationId,TransactionType,ReferenceNo,Quantity,TransactionDate")] InventoryTransaction inventoryTransaction)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inventoryTransaction);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations.Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    inventoryTransaction.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    inventoryTransaction.ProductId);

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    inventoryTransaction.WarehouseId);
            return View(inventoryTransaction);
        }

        // GET: InventoryTransactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryTransaction = await _context.InventoryTransactions.FindAsync(id);
            if (inventoryTransaction == null)
            {
                return NotFound();
            }
            ViewData["LocationId"] =
                new SelectList(
                    _context.Locations.Where(l => !l.IsDeleted),
                    "Id",
                    "LocationName",
                    inventoryTransaction.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    inventoryTransaction.ProductId);

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    inventoryTransaction.WarehouseId);
            return View(inventoryTransaction);
        }

        // POST: InventoryTransactions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,WarehouseId,LocationId,TransactionType,ReferenceNo,Quantity,TransactionDate")] InventoryTransaction inventoryTransaction)
        {
            if (id != inventoryTransaction.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inventoryTransaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InventoryTransactionExists(inventoryTransaction.Id))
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
                    inventoryTransaction.LocationId);

            ViewData["ProductId"] =
                new SelectList(
                    _context.Products.Where(p => !p.IsDeleted),
                    "Id",
                    "ProductName",
                    inventoryTransaction.ProductId);

            ViewData["WarehouseId"] =
                new SelectList(
                    _context.Warehouses.Where(w => !w.IsDeleted),
                    "Id",
                    "WarehouseName",
                    inventoryTransaction.WarehouseId);
            return View(inventoryTransaction);
        }

        // GET: InventoryTransactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inventoryTransaction = await _context.InventoryTransactions
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (inventoryTransaction == null)
            {
                return NotFound();
            }

            return View(inventoryTransaction);
        }

        // POST: InventoryTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inventoryTransaction = await _context.InventoryTransactions.FindAsync(id);
            if (inventoryTransaction != null)
            {
                _context.InventoryTransactions.Remove(inventoryTransaction);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InventoryTransactionExists(int id)
        {
            return _context.InventoryTransactions.Any(e => e.Id == id);
        }
    }
}
