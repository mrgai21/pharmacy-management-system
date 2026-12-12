using Pharmacy.Application.Features.Inventory;

namespace Pharmacy.Tests;

public sealed class StockCountPolicyTests
{
    [Fact]
    public void Physical_counts_allow_zero_and_base_unit_fractions()
    {
        Assert.True(StockCountPolicy.IsValidCount(0m));
        Assert.True(StockCountPolicy.IsValidCount(2.375m));
        Assert.True(StockCountPolicy.IsValidCount(999_999_999_999_999.999m));
    }

    [Fact]
    public void Physical_counts_must_fit_database_precision_without_rounding()
    {
        Assert.False(StockCountPolicy.IsValidCount(-1m));
        Assert.False(StockCountPolicy.IsValidCount(0.0001m));
        Assert.False(StockCountPolicy.IsValidCount(1_000_000_000_000_000m));
    }
}
