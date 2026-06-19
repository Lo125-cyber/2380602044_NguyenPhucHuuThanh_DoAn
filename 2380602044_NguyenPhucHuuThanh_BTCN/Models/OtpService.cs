using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.EntityFrameworkCore;

public class OtpService
{
    private readonly ApplicationDbContext _context;
    public OtpService(ApplicationDbContext context) => _context = context;
    public async Task<string> GenerateOtp(string userId)
    {
        var code = new Random().Next(100000, 999999).ToString();
        var otp = new OtpCode
        {
            UserId = userId,
            Code = code,
            ExpiredAt = DateTime.Now.AddMinutes(1), //thời gian hiệu lực của OTP là 1 phút
            Used = false
        };
        _context.OtpCodes.Add(otp);
        await _context.SaveChangesAsync();
        return code;
    }
    //Hàm kiểm tra logic, trả về bool hoặc object, không trả về IActionResult
    public async Task<bool> VerifyOtp(string userId, string otpCode)
    {
        var otpDb = await _context.OtpCodes.FirstOrDefaultAsync(o => o.UserId == userId && o.Code == otpCode && o.ExpiredAt > DateTime.Now && !o.Used);
        if (otpDb == null) return false;
        otpDb.Used = true;
        await _context.SaveChangesAsync();
        return true;
    }
}
