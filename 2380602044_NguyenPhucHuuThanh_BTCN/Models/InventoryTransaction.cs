using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class InventoryTransaction
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public int LocationId { get; set; }

        public string TransactionType { get; set; } = string.Empty;

        public string ReferenceNo { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }
    }
}