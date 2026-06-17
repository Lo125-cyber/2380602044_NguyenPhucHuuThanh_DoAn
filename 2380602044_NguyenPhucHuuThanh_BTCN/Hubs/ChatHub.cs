using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Hubs
{
    // Bắt buộc phải kế thừa từ Hub của SignalR
    public class ChatHub : Hub
    {
        public async Task SendMessage(string message)
        {
            // Lấy tên đầy đủ của người dùng đang đăng nhập thông qua Claims
            var fullName = Context.User?.Identity?.Name ?? "Nhân viên";
            var email = Context.User?.FindFirst(ClaimTypes.Email)?.Value ?? "";

            // Định dạng thời gian gửi tin nhắn
            var timeSent = DateTime.Now.ToString("HH:mm");

            // Phát tin nhắn này đến TẤT CẢ mọi người đang online trên trang chủ
            await Clients.All.SendAsync("ReceiveMessage", fullName, email, message, timeSent);
        }
    }
}
