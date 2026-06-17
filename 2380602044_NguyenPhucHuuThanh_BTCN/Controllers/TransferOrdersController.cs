using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    // Khóa toàn bộ Controller này, chỉ cho phép WarehouseStaff thao tác chuyên môn
    [Authorize(Roles = "WarehouseStaff")]
    public class TransferOrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransferOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TransferOrder
        public async Task<IActionResult> Index()
        {
            var transferOrders = await _context.TransferOrders
                .Include(t => t.DestinationWarehouse)
                .Include(t => t.SourceWarehouse)
                .ToListAsync();
            return View(transferOrders);
        }

        // GET: TransferOrder/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var transferOrder = await _context.TransferOrders
                .Include(t => t.DestinationWarehouse)
                .Include(t => t.SourceWarehouse)
                .Include(t => t.Details)!
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (transferOrder == null) return NotFound();

            return View(transferOrder);
        }

        // GET: TransferOrder/Create
        public IActionResult Create()
        {
            ViewData["DestinationWarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");
            ViewData["SourceWarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName");
            return View();
        }

        // POST: TransferOrder/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransferOrder transferOrder)
        {
            if (transferOrder.SourceWarehouseId == transferOrder.DestinationWarehouseId)
            {
                ModelState.AddModelError(string.Empty, "Kho nguồn và kho đích không được trùng nhau.");
            }

            if (ModelState.IsValid)
            {
                transferOrder.CreatedDate = DateTime.Now;
                transferOrder.Status = "Draft"; // Mặc định khi tạo phiếu
                _context.Add(transferOrder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["DestinationWarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", transferOrder.DestinationWarehouseId);
            ViewData["SourceWarehouseId"] = new SelectList(_context.Warehouses.Where(w => !w.IsDeleted), "Id", "WarehouseName", transferOrder.SourceWarehouseId);
            return View(transferOrder);
        }
    }
}