using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class GoodsReceipt
    {
        public int Id { get; set; }

        [Required]
        public string ReceiptNo { get; set; } = string.Empty;

        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        public int WarehouseId { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        public string? CreatedByUserId { get; set; }

        public ApplicationUser? CreatedByUser { get; set; }

        public ICollection<GoodsReceiptDetail>? Details { get; set; }
    }
}