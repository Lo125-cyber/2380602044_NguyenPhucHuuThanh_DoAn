namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IChatRateLimitService
    {
        Task<string?> ValidateAsync(HttpContext httpContext, string message, CancellationToken cancellationToken = default);
    }
}
