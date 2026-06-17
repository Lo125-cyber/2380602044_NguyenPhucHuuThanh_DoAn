using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        // CHUẨN HÓA 1: Gộp tất cả vào duy nhất 1 Constructor để Dependency Injection hoạt động ổn định
        public AccountController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError(string.Empty, "Tài khoản hoặc mật khẩu không chính xác.");
            }
            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model, string role)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    string selectedRole = string.IsNullOrEmpty(role) ? "SalesStaff" : role;
                    await _userManager.AddToRoleAsync(user, selectedRole);

                    return RedirectToAction("Login", "Account");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // CHUẨN HÓA 2: Sử dụng bộ cấu hình External Login của Identity thay vì gọi Challenge thuần
        [HttpGet]
        public IActionResult LoginWithGoogle()
        {
            string redirectUrl = Url.Action("GoogleCallback", "Account");
            var properties = _signInManager.ConfigureExternalAuthenticationProperties("Google", redirectUrl);
            return Challenge(properties, "Google");
        }

        // CHUẨN HÓA 3: Xử lý đồng bộ dữ liệu chuẩn Identity (Đăng ký/Đăng nhập tự động đồng bộ vai trò)
        [HttpGet]
        public async Task<IActionResult> GoogleCallback()
        {
            // Lấy thông tin đăng nhập từ nhà cung cấp bên ngoài (Google) thông qua Identity
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null) return RedirectToAction("Login");

            // Thử đăng nhập bằng thông tin Google (nếu tài khoản này đã từng liên kết trước đó)
            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            // Nếu chưa đăng nhập được -> Nghĩa là Email này đăng nhập lần đầu
            var email = info.Principal.FindFirstValue(ClaimTypes.Email);
            var name = info.Principal.FindFirstValue(ClaimTypes.Name);

            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login");

            // Tìm xem trong hệ thống Identity đã tồn tại user có Email này chưa
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                // Đồng bộ thực thể hoàn toàn về ApplicationUser của đồ án
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = name ?? "Người dùng Google"
                };

                // Tạo user mới vào hệ thống Identity (Không cần mật khẩu vì đăng nhập qua bên thứ 3)
                var createResult = await _userManager.CreateAsync(user);
                if (createResult.Succeeded)
                {
                    // Mặc định gán quyền WarehouseStaff như logic ban đầu của bạn
                    await _userManager.AddToRoleAsync(user, "WarehouseStaff");
                }
                else
                {
                    return RedirectToAction("Login");
                }
            }

            // Liên kết tài khoản Identity nội bộ vừa tìm/tạo với định danh Google của họ
            var addLoginResult = await _userManager.AddLoginAsync(user, info);

            // Tiến hành đăng nhập chính thức vào hệ thống với đầy đủ Claims và Quyền hạn (Role)
            await _signInManager.SignInAsync(user, isPersistent: false);

            return RedirectToAction("Index", "Home");
        }
    }
}