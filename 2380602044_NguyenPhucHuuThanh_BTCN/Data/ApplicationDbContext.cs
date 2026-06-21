using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Location> Locations { get; set; }

        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductMedia> ProductMedias { get; set; }

        public DbSet<Inventory> Inventories { get; set; }

        public DbSet<GoodsReceipt> GoodsReceipts { get; set; }
        public DbSet<GoodsReceiptDetail> GoodsReceiptDetails { get; set; }

        public DbSet<GoodsIssue> GoodsIssues { get; set; }
        public DbSet<GoodsIssueDetail> GoodsIssueDetails { get; set; }

        public DbSet<TransferOrder> TransferOrders { get; set; }
        public DbSet<TransferOrderDetail> TransferOrderDetails { get; set; }

        public DbSet<StockCount> StockCounts { get; set; }
        public DbSet<StockCountDetail> StockCountDetails { get; set; }

        public DbSet<StockAdjustment> StockAdjustments { get; set; }

        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<OtpCode> OtpCodes { get; set; }

        //Cấu hình TransferOrder
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var foreignKey in builder.Model
             .GetEntityTypes()
             .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            builder.Entity<TransferOrder>()
                .HasOne(t => t.SourceWarehouse)
                .WithMany()
                .HasForeignKey(t => t.SourceWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TransferOrder>()
                .HasOne(t => t.DestinationWarehouse)
                .WithMany()
                .HasForeignKey(t => t.DestinationWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GoodsIssueDetail>()
                .HasOne(g => g.Location)
                .WithMany()
                .HasForeignKey(g => g.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GoodsIssueDetail>()
                .HasOne(g => g.Product)
                .WithMany()
                .HasForeignKey(g => g.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Inventory>()
                .HasIndex(i => new { i.ProductId, i.WarehouseId, i.LocationId })
                .IsUnique();

            builder.Entity<StockCount>()
                .HasIndex(s => s.CountNo)
                .IsUnique();

            builder.Entity<StockAdjustment>()
                .HasIndex(s => s.AdjustmentNo)
                .IsUnique();

            builder.Entity<StockAdjustment>()
                .Property(s => s.RowVersion)
                .IsRowVersion();
        }
    }
}
