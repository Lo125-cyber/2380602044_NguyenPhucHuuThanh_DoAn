namespace _2380602044_NguyenPhucHuuThanh_BTCN.Services
{
    public interface IInventoryTransactionService
    {
        Task ApplyChangeAsync(
            int productId,
            int warehouseId,
            int locationId,
            int quantityDelta,
            string transactionType,
            string referenceNo,
            string? performedByUserId,
            string? note,
            CancellationToken cancellationToken = default);
    }
}
