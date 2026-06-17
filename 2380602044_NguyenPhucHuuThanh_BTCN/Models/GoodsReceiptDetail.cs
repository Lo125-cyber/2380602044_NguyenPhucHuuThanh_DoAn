using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class GoodsReceiptDetail
    {
        public int Id { get; set; }

        public int GoodsReceiptId { get; set; }

        public int ProductId { get; set; }

        public int LocationId { get; set; }

        public int Quantity { get; set; }

        [ForeignKey(nameof(GoodsReceiptId))]
        public GoodsReceipt? GoodsReceipt { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }
    }
}