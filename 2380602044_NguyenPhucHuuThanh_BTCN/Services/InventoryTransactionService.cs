using _2380602044_NguyenPhucHuuThanh_BTCN.Data;
using _2380602044_NguyenPhucHuuThanh_BTCN.Models;
using Microsoft.EntityFrameworkCore;

namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public sealed class InventoryTransactionService : IInventoryTransactionService
    {
        private readonly ApplicationDbContext _context;

        public InventoryTransactionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ApplyChangeAsync(
            int productId,
            int warehouseId,
            int locationId,
            int quantityDelta,
            string transactionType,
            string referenceNo,
            string? performedByUserId,
            string? note,
            CancellationToken cancellationToken = default)
        {
            if (quantityDelta == 0)
            {
                throw new InvalidOperationException("So luong dieu chinh phai khac 0.");
            }

            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(
                    i => i.ProductId == productId
                        && i.WarehouseId == warehouseId
                        && i.LocationId == locationId,
                    cancellationToken);

            if (inventory == null)
            {
                if (quantityDelta < 0)
                {
                    throw new InvalidOperationException("Khong tim thay ton kho de tru.");
                }

                inventory = new Inventory
                {
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    LocationId = locationId,
                    Quantity = 0
                };

                _context.Inventories.Add(inventory);
            }

            var newQuantity = inventory.Quantity + quantityDelta;
            if (newQuantity < 0)
            {
                throw new InvalidOperationException("So luong ton kho khong du de thuc hien thao tac.");
            }

            inventory.Quantity = newQuantity;

            _context.InventoryTransactions.Add(new InventoryTransaction
            {
                ProductId = productId,
                WarehouseId = warehouseId,
                LocationId = locationId,
                TransactionType = transactionType,
                ReferenceNo = referenceNo,
                Quantity = quantityDelta,
                TransactionDate = DateTime.Now,
                PerformedByUserId = performedByUserId,
                Note = note
            });
        }
    }
}
