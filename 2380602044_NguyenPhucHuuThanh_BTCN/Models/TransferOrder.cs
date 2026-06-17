using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class TransferOrder
    {
        public int Id { get; set; }

        [Required]
        public string TransferNo { get; set; } = string.Empty;

        public int SourceWarehouseId { get; set; }

        public int DestinationWarehouseId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Draft";

        [ForeignKey(nameof(SourceWarehouseId))]
        public Warehouse? SourceWarehouse { get; set; }

        [ForeignKey(nameof(DestinationWarehouseId))]
        public Warehouse? DestinationWarehouse { get; set; }

        public ICollection<TransferOrderDetail>? Details { get; set; }
    }
}