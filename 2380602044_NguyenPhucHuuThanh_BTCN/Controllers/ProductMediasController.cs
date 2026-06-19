using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    public class ProductMediasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductMediasController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: ProductMedias
        // GET: ProductMedias
        public async Task<IActionResult> Index()
        {
            // 1. Lấy toàn bộ danh sách đa phương tiện kèm thông tin Product
            var allMedia = await _context.ProductMedias.Include(p => p.Product).ToListAsync();

            // 2. Gom nhóm theo mã sản phẩm (ProductId)
            var uniqueProductMedias = allMedia
                .GroupBy(m => m.ProductId)
                .Select(g => g.FirstOrDefault(m => m.MediaType == "Image") ?? g.First())
                .ToList();

            // 3. Truyền danh sách đã rút gọn (mỗi sản phẩm 1 ảnh đầu tiên) sang View
            return View(uniqueProductMedias);
        }

        // GET: ProductMedias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productMedia = await _context.ProductMedias
                .Include(p => p.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (productMedia == null)
            {
                return NotFound();
            }

            // Lấy toàn bộ danh sách hình ảnh và video thuộc cùng ProductId này
            var allMediaOfProduct = await _context.ProductMedias
                .Where(m => m.ProductId == productMedia.ProductId)
                .ToListAsync();

            // Đưa danh sách tổng hợp vào ViewBag để truyền sang View hiển thị
            ViewBag.AllMedia = allMediaOfProduct;

            return View(productMedia);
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
        public async Task<IActionResult> Create([Bind("ProductId")] ProductMedia productMedia, List<IFormFile> imageFiles, IFormFile? videoFile, [FromServices] CloudinaryService _cloudinaryService)
        {
            // 1. Kiểm tra cơ bản
            if (productMedia.ProductId <= 0)
            {
                ModelState.AddModelError("ProductId", "❌ Vui lòng chọn sản phẩm.");
            }

            if (imageFiles == null || imageFiles.Count == 0)
            {
                ModelState.AddModelError("imageFiles", "❌ Vui lòng chọn ít nhất 1 hình ảnh.");
            }
            else if (imageFiles.Count > 5)
            {
                ModelState.AddModelError("imageFiles", "❌ Tối đa 5 hình ảnh.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // 2. Xử lý Upload Hình ảnh
                    foreach (var file in imageFiles)
                    {
                        if (file.Length > 0)
                        {
                            var result = await _cloudinaryService.UploadFileAsync(file, "image");

                            _context.ProductMedias.Add(new ProductMedia
                            {
                                ProductId = productMedia.ProductId,
                                FilePath = result.Url,
                                PublicId = result.PublicId,
                                MediaType = "Image"
                            });
                        }
                    }

                    // 3. Xử lý Upload Video (nếu có)
                    if (videoFile != null && videoFile.Length > 0)
                    {
                        var result = await _cloudinaryService.UploadFileAsync(videoFile, "video");

                        _context.ProductMedias.Add(new ProductMedia
                        {
                            ProductId = productMedia.ProductId,
                            FilePath = result.Url,
                            PublicId = result.PublicId,
                            MediaType = "Video"
                        });
                    }

                    // 4. Lưu vào Database
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "❌ Lỗi hệ thống khi upload: " + ex.Message);
                }
            }

            // Nếu có lỗi, nạp lại dữ liệu cho Dropdown
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", productMedia.ProductId);
            return View(productMedia);
        }

        // GET: ProductMedias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Lấy thông tin Media hiện tại kèm theo bảng Product
            var productMedia = await _context.ProductMedias.Include(p => p.Product).FirstOrDefaultAsync(m => m.Id == id);
            if (productMedia == null)
            {
                return NotFound();
            }

            // LẤY TOÀN BỘ ALBUM hiện tại của sản phẩm này để hiển thị ra giao diện Edit
            var currentAlbum = await _context.ProductMedias
                .Where(m => m.ProductId == productMedia.ProductId)
                .ToListAsync();
            ViewBag.CurrentAlbum = currentAlbum;

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "ProductName", productMedia.ProductId);
            return View(productMedia);
        }
        // POST: ProductMedias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, List<int> deleteIds, List<IFormFile> newImageFiles, IFormFile? newVideoFile, [FromServices] CloudinaryService _cloudinaryService)
        {
            // Lấy thông tin bản ghi hiện tại để biết ProductId
            var existingMedia = await _context.ProductMedias.FindAsync(id);
            if (existingMedia == null) return NotFound();

            int currentProductId = existingMedia.ProductId;

            // 1. Xóa các file đã chọn
            if (deleteIds != null && deleteIds.Any())
            {
                foreach (var mediaId in deleteIds)
                {
                    var media = await _context.ProductMedias.FindAsync(mediaId);
                    if (media != null && media.ProductId == currentProductId)
                    {
                        await _cloudinaryService.DeleteFileAsync(media.PublicId, media.MediaType);
                        _context.ProductMedias.Remove(media);
                    }
                }
            }

            // 2. Thêm ảnh mới (nếu có)
            if (newImageFiles != null && newImageFiles.Count > 0)
            {
                foreach (var file in newImageFiles)
                {
                    if (file.Length > 0)
                    {
                        var result = await _cloudinaryService.UploadFileAsync(file, "image");
                        _context.ProductMedias.Add(new ProductMedia
                        {
                            ProductId = currentProductId, // Sử dụng biến đã lấy ở trên
                            FilePath = result.Url,
                            PublicId = result.PublicId,
                            MediaType = "Image"
                        });
                    }
                }
            }

            // 3. Thêm video mới (nếu có)
            if (newVideoFile != null && newVideoFile.Length > 0)
            {
                var result = await _cloudinaryService.UploadFileAsync(newVideoFile, "video");
                _context.ProductMedias.Add(new ProductMedia
                {
                    ProductId = currentProductId, // Sử dụng biến đã lấy ở trên
                    FilePath = result.Url,
                    PublicId = result.PublicId,
                    MediaType = "Video"
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: ProductMedias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productMedia = await _context.ProductMedias
                .Include(p => p.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (productMedia == null)
            {
                return NotFound();
            }

            // LẤY TOÀN BỘ ALBUM của sản phẩm này để hiển thị cảnh báo cho người dùng trước khi xóa
            var allMediaOfProduct = await _context.ProductMedias
                .Where(m => m.ProductId == productMedia.ProductId)
                .ToListAsync();

            ViewBag.AllMedia = allMediaOfProduct;

            return View(productMedia);
        }

        // POST: ProductMedias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, [FromServices] CloudinaryService _cloudinaryService)
        {
            var productMedia = await _context.ProductMedias.FindAsync(id);
            if (productMedia != null)
            {
                var allMediaOfProduct = await _context.ProductMedias
                    .Where(m => m.ProductId == productMedia.ProductId).ToListAsync();

                foreach (var media in allMediaOfProduct)
                {
                    // Xóa trên Cloudinary bằng PublicId
                    if (!string.IsNullOrEmpty(media.PublicId))
                    {
                        await _cloudinaryService.DeleteFileAsync(media.PublicId);
                    }
                }

                _context.ProductMedias.RemoveRange(allMediaOfProduct);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ProductMediaExists(int id)
        {
            return _context.ProductMedias.Any(e => e.Id == id);
        }
    }
}