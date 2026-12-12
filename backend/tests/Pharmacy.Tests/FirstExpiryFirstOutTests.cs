using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Services;
using Xunit;

namespace Pharmacy.Tests;

/// <summary>
/// First expiry, first out: a sale must come out of the batch that expires soonest, never an expired
/// batch, and must be refused when the batches cannot cover it.
/// </summary>
public sealed class FirstExpiryFirstOutTests
{
    private static readonly DateTime Today = new(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc);

    private static InventoryStock Batch(int id, DateTime expDate, decimal quantity) => new()
    {
        Id = id,
        ItemId = 1,
        BranchId = 1,
        Batch = $"B-{id}",
        ExpDate = expDate,
        Quantity = quantity
    };

    [Fact]
    public void Takes_the_soonest_expiring_batch_first()
    {
        var batches = new[]
        {
            Batch(1, Today.AddYears(2), 100),
            Batch(2, Today.AddMonths(1), 100),
            Batch(3, Today.AddMonths(6), 100)
        };

        var outcome = FirstExpiryFirstOutAllocator.Allocate(batches, 120, Today);

        Assert.True(outcome.IsSatisfied);
        Assert.Equal(2, outcome.Allocations.Count);
        Assert.Equal(2, outcome.Allocations[0].InventoryStockId);
        Assert.Equal(100, outcome.Allocations[0].Quantity);
        Assert.Equal(3, outcome.Allocations[1].InventoryStockId);
        Assert.Equal(20, outcome.Allocations[1].Quantity);
    }

    [Fact]
    public void Never_takes_an_expired_batch()
    {
        var batches = new[]
        {
            Batch(1, Today.AddDays(-1), 500),
            Batch(2, Today.AddMonths(3), 40)
        };

        var outcome = FirstExpiryFirstOutAllocator.Allocate(batches, 40, Today);

        Assert.True(outcome.IsSatisfied);
        Assert.Single(outcome.Allocations);
        Assert.Equal(2, outcome.Allocations[0].InventoryStockId);
        Assert.Equal(40, outcome.Available);
    }

    [Fact]
    public void Skips_empty_batches()
    {
        var batches = new[]
        {
            Batch(1, Today.AddMonths(1), 0),
            Batch(2, Today.AddMonths(2), 10)
        };

        var outcome = FirstExpiryFirstOutAllocator.Allocate(batches, 10, Today);

        Assert.Single(outcome.Allocations);
        Assert.Equal(2, outcome.Allocations[0].InventoryStockId);
    }

    [Fact]
    public void Reports_the_shortfall_when_stock_is_not_enough()
    {
        var batches = new[]
        {
            Batch(1, Today.AddMonths(1), 5),
            Batch(2, Today.AddMonths(2), 3)
        };

        var outcome = FirstExpiryFirstOutAllocator.Allocate(batches, 12, Today);

        Assert.False(outcome.IsSatisfied);
        Assert.Equal(8, outcome.Allocated);
        Assert.Equal(4, outcome.Shortfall);
        Assert.Equal(8, outcome.Available);
    }

    [Fact]
    public void Batches_expiring_on_the_same_day_are_taken_in_id_order()
    {
        var sameDay = Today.AddMonths(4);
        var batches = new[]
        {
            Batch(7, sameDay, 10),
            Batch(3, sameDay, 10)
        };

        var outcome = FirstExpiryFirstOutAllocator.Allocate(batches, 15, Today);

        Assert.Equal(3, outcome.Allocations[0].InventoryStockId);
        Assert.Equal(10, outcome.Allocations[0].Quantity);
        Assert.Equal(7, outcome.Allocations[1].InventoryStockId);
        Assert.Equal(5, outcome.Allocations[1].Quantity);
    }

    [Fact]
    public void A_batch_expiring_today_is_still_sellable()
    {
        var outcome = FirstExpiryFirstOutAllocator.Allocate(new[] { Batch(1, Today, 10) }, 10, Today);

        Assert.True(outcome.IsSatisfied);
    }

    [Fact]
    public void Nothing_is_allocated_for_a_zero_quantity()
    {
        var outcome = FirstExpiryFirstOutAllocator.Allocate(new[] { Batch(1, Today.AddMonths(1), 10) }, 0, Today);

        Assert.Empty(outcome.Allocations);
        Assert.Equal(0m, outcome.Allocated);
        Assert.True(outcome.IsSatisfied);
    }
}
