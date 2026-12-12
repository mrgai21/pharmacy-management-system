using Pharmacy.Domain.Entities;

namespace Pharmacy.Domain.Services;

/// <summary>How much of a sale line came out of one batch.</summary>
public sealed record BatchAllocation(int InventoryStockId, string? Batch, DateTime ExpDate, decimal Quantity);

/// <summary>The result of planning a sale line against the batches on hand.</summary>
public sealed record AllocationOutcome(
    IReadOnlyList<BatchAllocation> Allocations,
    decimal Requested,
    decimal Allocated,
    decimal Available)
{
    public decimal Shortfall => Math.Max(0m, Requested - Allocated);

    public bool IsSatisfied => Shortfall == 0m;
}

/// <summary>
/// First expiry, first out: a sale takes stock from the batch that expires soonest, then the next,
/// and so on. Expired batches and empty batches are never used. The plan is computed before anything
/// is saved, so a sale that cannot be covered is refused instead of half-applied.
/// </summary>
public static class FirstExpiryFirstOutAllocator
{
    public static AllocationOutcome Allocate(
        IEnumerable<InventoryStock> batches,
        decimal requested,
        DateTime asOf)
    {
        ArgumentNullException.ThrowIfNull(batches);

        if (requested <= 0)
        {
            return new AllocationOutcome([], requested, 0m, 0m);
        }

        var today = asOf.Date;

        var usable = batches
            .Where(batch => batch.Quantity > 0 && batch.ExpDate.Date >= today)
            .OrderBy(batch => batch.ExpDate.Date)
            .ThenBy(batch => batch.Id)
            .ToList();

        var available = usable.Sum(batch => batch.Quantity);
        var allocations = new List<BatchAllocation>();
        var remaining = requested;

        foreach (var batch in usable)
        {
            if (remaining <= 0)
            {
                break;
            }

            var take = Math.Min(batch.Quantity, remaining);

            allocations.Add(new BatchAllocation(batch.Id, batch.Batch, batch.ExpDate, take));
            remaining -= take;
        }

        return new AllocationOutcome(allocations, requested, requested - remaining, available);
    }
}
