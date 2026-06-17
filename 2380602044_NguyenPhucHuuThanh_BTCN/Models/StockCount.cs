using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class StockCount
    {
        public int Id { get; set; }

        [Required]
        public string CountNo { get; set; } = string.Empty;

        public int WarehouseId { get; set; }

        public DateTime CountDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        public ICollection<StockCountDetail>? Details { get; set; }
    }
}