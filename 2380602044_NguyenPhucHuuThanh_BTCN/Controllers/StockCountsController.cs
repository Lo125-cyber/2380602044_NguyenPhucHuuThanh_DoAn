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
            var applicationDbContext = _context.StockCounts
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

            // ✅ SỬA LỖI: Sử dụng s.Details chính xác theo cấu trúc Entity của Model
            var stockCount = await _context.StockCounts
                .Include(s => s.Warehouse)
                .Include(s => s.Details)
                    .ThenInclude(d => d.Product)
                .Include(s => s.Details)
                    .ThenInclude(d => d.Location)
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
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");

            ViewBag.ProductId = _context.Products
                .Where(p => !p.IsDeleted)
                .Select(p => new { value = p.Id, text = p.ProductName })
                .ToList();

            ViewBag.LocationId = _context.Locations
                .Where(l => !l.IsDeleted)
                .Select(l => new { value = l.Id, text = l.LocationCode })
                .ToList();

            return View();
        }

        // POST: StockCounts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StockCount stockCount)
        {
            if (stockCount.Details == null || !stockCount.Details.Any())
            {
                ModelState.AddModelError("", "Vui lòng thêm ít nhất một sản phẩm để tiến hành kiểm kê!");
            }

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    _context.StockCounts.Add(stockCount);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", "Có lỗi xảy ra khi lưu dữ liệu: " + ex.Message);
                }
            }

            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", stockCount.WarehouseId);
            ViewBag.ProductId = _context.Products.Where(p => !p.IsDeleted).Select(p => new { value = p.Id, text = p.ProductName }).ToList();
            ViewBag.LocationId = _context.Locations.Where(l => !l.IsDeleted).Select(l => new { value = l.Id, text = l.LocationCode }).ToList();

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
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", stockCount.WarehouseId);
            return View(stockCount);
        }

        // POST: StockCounts/Edit/5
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
            ViewData["WarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", stockCount.WarehouseId);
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
                .Include(s => s.Details)
                    .ThenInclude(d => d.Product)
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
            // ✅ SỬA LỖI: Đồng bộ gọi s.Details để xóa sạch các chi tiết phụ thuộc tránh lỗi khóa ngoại FK
            var stockCount = await _context.StockCounts
                .Include(s => s.Details)
                .FirstOrDefaultAsync(m => m.Id == id);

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