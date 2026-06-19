using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Views.Account;

public class VerifyOTPModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public VerifyOTPModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public string OtpInput { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var savedOtp = HttpContext.Session.GetString("Register_OTP");

        // Kiểm tra null và so sánh
        if (string.IsNullOrEmpty(savedOtp) || OtpInput != savedOtp)
        {
            ModelState.AddModelError("", "Mã OTP không đúng hoặc đã hết hạn!");
            return Page();
        }

        var email = HttpContext.Session.GetString("Register_Email");
        var password = HttpContext.Session.GetString("Register_Password");
        var returnUrl = HttpContext.Session.GetString("Register_ReturnUrl") ?? "~/";

        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User");
            await _signInManager.SignInAsync(user, isPersistent: false);

            // DỌN DẸP SESSION SAU KHI ĐĂNG KÝ XONG
            HttpContext.Session.Remove("Register_OTP");
            HttpContext.Session.Remove("Register_Email");
            HttpContext.Session.Remove("Register_Password");

            return LocalRedirect(returnUrl);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
        return Page();
    }
}