using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class StockCountDetail
    {
        public int Id { get; set; }

        public int StockCountId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "San pham khong hop le.")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vi tri luu kho khong hop le.")]
        public int LocationId { get; set; }

        public int SystemQty { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "So luong thuc te phai lon hon hoac bang 0.")]
        public int ActualQty { get; set; }

        public int Difference { get; set; }

        [StringLength(500)]
        public string? DifferenceReason { get; set; }

        [ForeignKey(nameof(StockCountId))]
        public StockCount? StockCount { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }
    }
}
