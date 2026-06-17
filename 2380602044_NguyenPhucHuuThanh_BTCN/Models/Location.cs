using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string LocationCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LocationName { get; set; } = string.Empty;

        public int WarehouseId { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}