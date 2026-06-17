using System.ComponentModel.DataAnnotations;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class Warehouse
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string WarehouseCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string WarehouseName { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Address { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Location>? Locations { get; set; }
    }
}