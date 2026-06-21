namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public sealed class InventoryMovementInfo
    {
        public string ProductName { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public DateTime OccurredAt { get; set; }
    }
}
