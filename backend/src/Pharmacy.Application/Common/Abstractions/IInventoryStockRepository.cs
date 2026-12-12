using Pharmacy.Domain.Entities;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Common.Abstractions;

public sealed record StockQuery(int? ItemId, int? BranchId, bool IncludeExpired, int Page, int PageSize);

/// <summary>Persistence for stock batches.</summary>
public interface IInventoryStockRepository
{
    Task<IReadOnlyList<InventoryStock>> GetBatchesAsync(StockQuery query, CancellationToken cancellationToken);

    Task<int> CountAsync(StockQuery query, CancellationToken cancellationToken);

    Task<InventoryStock?> FindBatchAsync(
        int itemId,
        int branchId,
        string? batch,
        DateTime expDate,
        CancellationToken cancellationToken);

    /// <summary>
    /// Batches that may be sold today for one item in one branch: still on hand, not expired.
    /// Tracked, because a sale decrements them.
    /// </summary>
    Task<IReadOnlyList<InventoryStock>> GetSellableBatchesAsync(
        int itemId,
        int branchId,
        DateTime asOf,
        CancellationToken cancellationToken);

    Task<InventoryStock?> GetForAdjustmentAsync(int stockId, CancellationToken cancellationToken);
    Task<PagedResult<StockAdjustment>> GetAdjustmentsAsync(int stockId, int page, int pageSize, CancellationToken cancellationToken);
    void AddAdjustment(StockAdjustment entry);
    void Add(InventoryStock stock);
}
