using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin,WarehouseStaff,SalesStaff")] // Cả 3 quyền đều được vào tra cứu
    public class InventoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Inventories
        public async Task<IActionResult> Index(string searchString)
        {
            var query = _context.Inventories
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(i => i.Product!.ProductName.Contains(searchString) || i.Product.SKU.Contains(searchString));
            }

            return View(await query.ToListAsync());
        }

        // GET: Inventories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var inventory = await _context.Inventories
                .Include(i => i.Location)
                .Include(i => i.Product)
                .Include(i => i.Warehouse)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (inventory == null) return NotFound();

            return View(inventory);
        }
    }
}