using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using _2380602044_NguyenPhucHuuThanh_BTCN.Repositories;
using _2380602044_NguyenPhucHuuThanh_BTCN.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

var builder = WebApplication.CreateBuilder(args);

// 1. C?u h?nh h? th?ng Authentication (Cookie làm g?c + Google làm c?ng ph?)
builder.Services.AddAuthentication()
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
});

// Socket
builder.Services.AddSignalR();


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.Configure<GeminiOptions>(builder.Configuration.GetSection(GeminiOptions.SectionName));
builder.Services.AddScoped<OtpService>();
builder.Services.AddHttpClient<IChatService, ChatService>();
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(1);
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Cấu hình quy tắc mật khẩu
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = true; // Ký tự đặc biệt
    options.Password.RequireUppercase = true;       // Chữ hoa
    options.Password.RequireLowercase = true;
    options.Password.RequireDigit = true;
    options.Password.RequiredUniqueChars = 1;

    // Cấu hình khóa tài khoản nếu nhập sai nhiều lần (tùy chọn)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<CloudinaryService>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddControllersWithViews();
builder.Services.AddTransient<_2380602044_NguyenPhucHuuThanh_BTCN.Repositories.IEmailSender, _2380602044_NguyenPhucHuuThanh_BTCN.Repositories.EmailSender>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//SEED Roles 
using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    string[] roles =
    {
        "Admin",
        "WarehouseStaff",
        "SalesStaff"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
// SEED ADMIN
using (var scope = app.Services.CreateScope())
{
    var userManager =
        scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    string email = "admin@gmail.com";

    var admin = await userManager.FindByEmailAsync(email);

    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = "System Admin"
        };

        await userManager.CreateAsync(admin, "Admin@123");

        await userManager.AddToRoleAsync(admin, "Admin");
    }
}
// socket
app.MapHub<_2380602044_NguyenPhucHuuThanh_BTCN.Hubs.ChatHub>("/chatHub");
app.Run();
