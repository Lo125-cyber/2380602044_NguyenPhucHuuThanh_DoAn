using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ duy nhất Admin mới được vào khu vực này
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<ApplicationUser> _userManager, RoleManager<IdentityRole> _roleManager)
        {
            this._userManager = _userManager;
            this._roleManager = _roleManager;
        }

        // 1. GET: Users (Danh sách người dùng và vai trò hiện tại)
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userWithRoles = new List<UserRoleDisplayViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userWithRoles.Add(new UserRoleDisplayViewModel
                {
                    UserId = user.Id,
                    FullName = user.FullName,
                    Email = user.Email!,
                    CurrentRole = roles.FirstOrDefault() ?? "Chưa phân quyền"
                });
            }

            return View(userWithRoles);
        }

        // 2. GET: Users/EditRole/id (Giao diện đổi quyền)
        public async Task<IActionResult> EditRole(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);

            // BẢO VỆ CHẶN NGANG CẤP: Nếu user mục tiêu là Admin -> Khóa ngay, không cho sửa
            if (currentRoles.Contains("Admin"))
            {
                TempData["ErrorMessage"] = "⚠️ Không thể chỉnh sửa hoặc hạ quyền của tài khoản Admin khác!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.UserId = user.Id;
            ViewBag.UserEmail = user.Email;
            ViewBag.FullName = user.FullName;
            ViewBag.CurrentRole = currentRoles.FirstOrDefault() ?? "Chưa phân quyền";

            // Chỉ cho phép Admin đổi qua lại giữa 2 quyền nhân viên (Không cho phép tự phong lên Admin)
            var availableRoles = new List<string> { "WarehouseStaff", "SalesStaff" };
            ViewBag.RolesList = new SelectList(availableRoles);

            return View();
        }

        // 3. POST: Users/EditRole
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);

            // KIỂM TRA LẠI Ở BACKEND (Tránh trường hợp cố tình phá mã HTML)
            if (currentRoles.Contains("Admin"))
            {
                TempData["ErrorMessage"] = "❌ Hành vi bị từ chối! Bạn không thể hạ cấp một Admin.";
                return RedirectToAction(nameof(Index));
            }

            // Xóa toàn bộ các quyền cũ của user này
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Thêm quyền mới được chỉ định
            var result = await _userManager.AddToRoleAsync(user, newRole);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Thành công! Đã chuyển đổi quyền của {user.FullName} thành {newRole}.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "Đã xảy ra lỗi trong quá trình cập nhật quyền.";
            return RedirectToAction(nameof(Index));
        }
    }

    // --- VIEW MODELS PHỤ TRỢ (Viết chung vào file để tránh tạo nhiều file lẻ) ---
    public class UserRoleDisplayViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CurrentRole { get; set; } = string.Empty;
    }
}