using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class StockCount
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string CountNo { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Kho kiem ke khong hop le.")]
        public int WarehouseId { get; set; }

        public DateTime CountDate { get; set; } = DateTime.Now;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? CreatedByUserId { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public ApplicationUser? CreatedByUser { get; set; }

        public ICollection<StockCountDetail>? Details { get; set; }
    }
}
