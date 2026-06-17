using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class StockAdjustment
    {
        public int Id { get; set; }

        public string AdjustmentNo { get; set; } = string.Empty;

        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public int LocationId { get; set; }

        public int AdjustQty { get; set; }

        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }
    }
}