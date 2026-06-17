using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class GoodsIssueDetail
    {
        public int Id { get; set; }

        public int GoodsIssueId { get; set; }

        public int ProductId { get; set; }

        public int LocationId { get; set; }

        public int Quantity { get; set; }

        // Snapshot
        public string ProductNameSnapshot { get; set; } = string.Empty;

        public string? UnitSnapshot { get; set; }

        [ForeignKey(nameof(GoodsIssueId))]
        public GoodsIssue? GoodsIssue { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }
    }
}