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
            TempData["ErrorMessage"] = "Nhat ky ton kho chi duoc tao tu nghiep vu kho, khong tao thu cong.";
            return RedirectToAction(nameof(Index));
        }

        // POST: InventoryTransactions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,WarehouseId,LocationId,TransactionType,ReferenceNo,Quantity,TransactionDate")] InventoryTransaction inventoryTransaction)
        {
            TempData["ErrorMessage"] = "Nhat ky ton kho chi duoc tao tu nghiep vu kho, khong tao thu cong.";
            return RedirectToAction(nameof(Index));
        }

        // GET: InventoryTransactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            TempData["ErrorMessage"] = "Nhat ky ton kho khong duoc sua thu cong.";
            return RedirectToAction(nameof(Index));
        }

        // POST: InventoryTransactions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,WarehouseId,LocationId,TransactionType,ReferenceNo,Quantity,TransactionDate")] InventoryTransaction inventoryTransaction)
        {
            TempData["ErrorMessage"] = "Nhat ky ton kho khong duoc sua thu cong.";
            return RedirectToAction(nameof(Index));
        }

        // GET: InventoryTransactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            TempData["ErrorMessage"] = "Nhat ky ton kho khong duoc xoa thu cong.";
            return RedirectToAction(nameof(Index));
        }

        // POST: InventoryTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            TempData["ErrorMessage"] = "Nhat ky ton kho khong duoc xoa thu cong.";
            return RedirectToAction(nameof(Index));
        }

        private bool InventoryTransactionExists(int id)
        {
            return _context.InventoryTransactions.Any(e => e.Id == id);
        }
    }
}
