using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Models
{
    public class StockAdjustment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string AdjustmentNo { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "San pham khong hop le.")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Kho khong hop le.")]
        public int WarehouseId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vi tri luu kho khong hop le.")]
        public int LocationId { get; set; }

        public int AdjustQty { get; set; }

        public int SystemQty { get; set; }

        public int ActualQty { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        public int? StockCountId { get; set; }

        public int? StockCountDetailId { get; set; }

        public string? CreatedByUserId { get; set; }

        public string? ApprovedByUserId { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public string? RejectedByUserId { get; set; }

        public DateTime? RejectedAt { get; set; }

        [StringLength(500)]
        public string? RejectedReason { get; set; }

        [Timestamp]
        public byte[]? RowVersion { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }

        [ForeignKey(nameof(WarehouseId))]
        public Warehouse? Warehouse { get; set; }

        [ForeignKey(nameof(LocationId))]
        public Location? Location { get; set; }

        [ForeignKey(nameof(StockCountId))]
        public StockCount? StockCount { get; set; }

        [ForeignKey(nameof(StockCountDetailId))]
        public StockCountDetail? StockCountDetail { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public ApplicationUser? CreatedByUser { get; set; }

        [ForeignKey(nameof(ApprovedByUserId))]
        public ApplicationUser? ApprovedByUser { get; set; }

        [ForeignKey(nameof(RejectedByUserId))]
        public ApplicationUser? RejectedByUser { get; set; }
    }
}
