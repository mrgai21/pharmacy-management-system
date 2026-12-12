using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

public sealed record ItemSearchCriteria(
    string? Search,
    ItemCategory? Category,
    ItemSubCategory? SubCategory,
    bool IncludeSuspended,
    int Page,
    int PageSize);

/// <summary>Persistence for <see cref="Item"/> and its packaging/classification data.</summary>
public interface IItemRepository
{
    Task<PagedResult<Item>> SearchAsync(ItemSearchCriteria criteria, CancellationToken cancellationToken);

    Task<Item?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> CodeExistsAsync(string code, int? excludeItemId, CancellationToken cancellationToken);

    Task<bool> BarcodeExistsAsync(string barcode, int? excludeItemId, CancellationToken cancellationToken);

    /// <summary>The item that carries this barcode exactly, or null. Barcodes are unique when present.</summary>
    Task<Item?> GetByBarcodeAsync(string barcode, CancellationToken cancellationToken);

    /// <summary>Next free item code, following the pharmacy's ITM-000001 pattern (FR-1.1).</summary>
    Task<string> GenerateNextCodeAsync(CancellationToken cancellationToken);

    /// <summary>Total quantity on hand for one item, in base units, across all batches.</summary>
    Task<decimal> GetTotalQuantityAsync(int itemId, CancellationToken cancellationToken);

    /// <summary>Total quantity on hand for several items at once, in base units.</summary>
    Task<IReadOnlyDictionary<int, decimal>> GetTotalQuantitiesAsync(
        IReadOnlyCollection<int> itemIds,
        CancellationToken cancellationToken);

    /// <summary>
    /// The price on the newest purchase line for an item, and the unit that price is for. The point of
    /// sale uses it to suggest a selling price; null when the item was never purchased.
    /// </summary>
    Task<(decimal SellPrice, Domain.Enums.ItemUnit UnitUsed)?> GetLatestPurchasePriceAsync(
        int itemId,
        CancellationToken cancellationToken);

    void Add(Item item);
}
