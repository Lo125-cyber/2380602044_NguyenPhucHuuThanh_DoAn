namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class OtpCode
    {
        public int OtpCodeId { get; set; }
        public string UserId { get; set; }
        public string Code { get; set; }
        public DateTime ExpiredAt { get; set; }
        public bool Used { get; set; }
    }
}
