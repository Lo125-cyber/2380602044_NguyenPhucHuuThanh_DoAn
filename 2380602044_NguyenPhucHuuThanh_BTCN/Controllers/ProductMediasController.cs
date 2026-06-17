using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    // Đã đồng bộ thêm chữ 's' vào tên Class để không bị lỗi 404
    public class ProductMediasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductMediasController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: ProductMedias/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName");
            return View();
        }

        // POST: ProductMedias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, List<IFormFile> mediaFiles)
        {
            if (productId <= 0 || mediaFiles == null || mediaFiles.Count == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn sản phẩm và ít nhất một file media.");
                ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", productId);
                return View();
            }

            // 1. Tạo thư mục lưu trữ trong wwwroot/uploads/products nếu chưa tồn tại
            string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "products");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 2. Vòng lặp bóc tách và lưu từng file
            foreach (var file in mediaFiles)
            {
                if (file.Length > 0)
                {
                    // Tạo tên file ngẫu nhiên tránh trùng lặp
                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // Ghi file vật lý xuống ổ đĩa cứng server
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    // 3. Phân biệt loại file dựa vào phần mở rộng (Extension)
                    string ext = Path.GetExtension(file.FileName).ToLower();
                    string mediaType = "Image";

                    if (ext == ".mp4" || ext == ".mov" || ext == ".avi" || ext == ".mkv")
                    {
                        mediaType = "Video";
                    }

                    // 4. Tạo đối tượng Model để chuẩn bị lưu DB
                    var productMedia = new ProductMedia
                    {
                        ProductId = productId,
                        FilePath = "/uploads/products/" + uniqueFileName,
                        MediaType = mediaType
                    };

                    _context.ProductMedias.Add(productMedia);
                }
            }

            // Lưu toàn bộ vào Database
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Bạn có thể bổ sung thêm hàm Index hiển thị danh sách tại đây nếu cần
        public async Task<IActionResult> Index()
        {
            var mediaList = await _context.ProductMedias.Include(p => p.Product).ToListAsync();
            return View(mediaList);
        }
    }
}