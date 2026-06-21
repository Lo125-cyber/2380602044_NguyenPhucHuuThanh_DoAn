namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public sealed class ProductStockInfo
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public int MinStock { get; set; }

        public int MaxStock { get; set; }

        public int TotalQuantity { get; set; }
    }
}
