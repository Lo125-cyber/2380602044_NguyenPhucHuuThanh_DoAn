using System.Net;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class ChatRequestException : Exception
    {
        public ChatRequestException(HttpStatusCode statusCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public HttpStatusCode StatusCode { get; }
    }
}
