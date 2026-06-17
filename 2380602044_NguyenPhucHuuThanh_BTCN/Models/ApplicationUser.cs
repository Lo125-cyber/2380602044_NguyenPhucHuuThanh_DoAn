using Microsoft.AspNetCore.Identity;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
    }
}