using System.ComponentModel.DataAnnotations;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class ProductCategory
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string CategoryCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsDeleted { get; set; } = false;

        public ICollection<Product>? Products { get; set; }
    }
}