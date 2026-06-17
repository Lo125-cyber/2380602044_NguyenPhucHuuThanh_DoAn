using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class StockCountDetail
    {
        public int Id { get; set; }

        public int StockCountId { get; set; }

        public int ProductId { get; set; }

        public int LocationId { get; set; }

        public int SystemQty { get; set; }

        public int ActualQty { get; set; }

        public int Difference { get; set; }

        [ForeignKey(nameof(StockCountId))]
        public StockCount? StockCount { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }
    }
}
