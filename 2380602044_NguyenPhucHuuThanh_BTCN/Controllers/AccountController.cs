using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using _2380602044_NguyenPhucHuuThanh_BTCN.Repositories;
using _2380602044_NguyenPhucHuuThanh_BTCN.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly OtpService _otpService;

        // CHUẨN HÓA 1: Gộp tất cả vào duy nhất 1 Constructor để Dependency Injection hoạt động ổn định
        public AccountController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            OtpService otpService)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _otpService = otpService;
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
                // Kiểm tra xem email đã tồn tại trong hệ thống chưa trước khi gửi OTP
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError(string.Empty, "Email này đã được đăng ký trong hệ thống!");
                    return View(model);
                }

                // 1. Tạo mã OTP ngẫu nhiên gồm 6 chữ số
                string otpCode = new Random().Next(100000, 999999).ToString();

                // 2. Lưu toàn bộ thông tin đăng ký tạm thời vào Session để sử dụng sau khi xác thực OTP thành công
                HttpContext.Session.SetString("Register_Email", model.Email);
                HttpContext.Session.SetString("Register_Password", model.Password);
                HttpContext.Session.SetString("Register_FullName", model.FullName ?? "");
                HttpContext.Session.SetString("Register_Role", string.IsNullOrEmpty(role) ? "SalesStaff" : role);
                HttpContext.Session.SetString("Register_OTP", otpCode);

                // 3. Tiến hành gửi Email thật chứa mã OTP tới người dùng thông qua IEmailSender
                var emailSender = HttpContext.RequestServices.GetRequiredService<IEmailSender>();
                string emailSubject = "Mã xác thực đăng ký tài khoản - WMS SYSTEM";
                string emailBody = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #eee; max-width: 600px;'>
                        <h2 style='color: #007bff;'>Chào mừng bạn đến với WMS SYSTEM</h2>
                        <p>Bạn đang thực hiện đăng ký tài khoản hệ thống. Vui lòng sử dụng mã OTP bên dưới để hoàn tất:</p>
                        <div style='background: #f8f9fa; padding: 15px; border-radius: 5px; text-align: center; margin: 20px 0;'>
                            <span style='font-size: 24px; font-weight: bold; letter-spacing: 5px; color: #dc3545;'>{otpCode}</span>
                        </div>
                        <p style='color: #6c757d; font-size: 12px;'>Mã xác thực này có hiệu lực trong vòng 5 phút. Vui lòng không chia sẻ mã này cho bất kỳ ai.</p>
                    </div>";

                try
                {
                    // Gửi email thực tế
                    await emailSender.SendEmailAsync(model.Email, emailSubject, emailBody);

                    // Chuyển hướng người dùng sang trang nhập OTP (Giao diện VerifyOtp của AccountController)
                    return RedirectToAction("VerifyOtp", "Account", new { email = model.Email });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Lỗi hệ thống không thể gửi email: {ex.Message}. Vui lòng thử lại!");
                }
            }
            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("WarehouseAiChatHistory");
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

        [HttpGet]
        public IActionResult VerifyOtp(string email)
        {
            // Lưu vào TempData để giữ giá trị email qua POST
            TempData["Email"] = email;
            return View();
        }
        // POST: /Account/VerifyOtp
        [HttpPost]
        public async Task<IActionResult> VerifyOtp(string email, string otp)
        {
            // 1. Lấy dữ liệu tạm thời từ Session ra đối chiếu
            var savedOtp = HttpContext.Session.GetString("Register_OTP");
            var savedEmail = HttpContext.Session.GetString("Register_Email");

            // Kiểm tra tính hợp lệ của mã OTP lưu trong Session
            if (string.IsNullOrEmpty(savedOtp) || otp != savedOtp || email != savedEmail)
            {
                ModelState.AddModelError("", "Mã OTP không chính xác hoặc phiên làm việc đã hết hạn!");
                TempData["Email"] = email;
                return View();
            }

            // 2. Nếu mã OTP khớp, lấy các thông tin đăng ký còn lại trong Session ra để tạo User thật
            var password = HttpContext.Session.GetString("Register_Password");
            var fullName = HttpContext.Session.GetString("Register_FullName");
            var role = HttpContext.Session.GetString("Register_Role");

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                EmailConfirmed = true // Email đã được xác thực thông qua mã OTP thật
            };

            // 3. Tiến hành tạo User vào Database thông qua UserManager
            var result = await _userManager.CreateAsync(user, password!);
            if (result.Succeeded)
            {
                // Gán quyền tương ứng
                await _userManager.AddToRoleAsync(user, role!);

                // Đăng nhập tự động cho người dùng sau khi đăng ký thành công
                await _signInManager.SignInAsync(user, isPersistent: false);

                // 4. Dọn dẹp sạch sẽ dữ liệu rác trong Session để bảo mật thông tin
                HttpContext.Session.Remove("Register_OTP");
                HttpContext.Session.Remove("Register_Email");
                HttpContext.Session.Remove("Register_Password");
                HttpContext.Session.Remove("Register_FullName");
                HttpContext.Session.Remove("Register_Role");

                // Điều hướng về trang chủ thành công
                return RedirectToAction("Index", "Home");
            }

            // Nếu xảy ra lỗi từ phía cấu hình mật khẩu của Identity, hiển thị lên màn hình
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            TempData["Email"] = email;
            return View();
        }

        
    } 
}
