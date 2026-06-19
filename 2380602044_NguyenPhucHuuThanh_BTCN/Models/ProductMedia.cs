using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class ProductMedia
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        public string FilePath { get; set; } = string.Empty;
        public string PublicId { get; set; } = string.Empty;

        public string MediaType { get; set; } = string.Empty;
    }
}