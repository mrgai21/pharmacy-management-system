using Pharmacy.Application.Features.Purchases;

namespace Pharmacy.Tests;

/// <summary>
/// The selling price a pharmacist types on the purchase screen: it has to be a real price, and a price
/// under the cost is allowed but has to be visible, so the rule and the flag live together.
/// </summary>
public sealed class PricingPolicyTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(2_000_000)]
    public void A_price_that_is_not_a_real_price_is_refused(decimal sellPrice) =>
        Assert.NotNull(PricingPolicy.Validate(sellPrice));

    [Theory]
    [InlineData(0.01)]
    [InlineData(12.5)]
    [InlineData(1500)]
    public void A_normal_price_is_accepted(decimal sellPrice) =>
        Assert.Null(PricingPolicy.Validate(sellPrice));

    [Fact]
    public void A_price_under_the_cost_is_flagged_but_allowed()
    {
        Assert.True(PricingPolicy.IsBelowCost(9, 10));
        Assert.Null(PricingPolicy.Validate(9));
    }

    [Fact]
    public void A_price_at_or_above_the_cost_is_not_flagged()
    {
        Assert.False(PricingPolicy.IsBelowCost(10, 10));
        Assert.False(PricingPolicy.IsBelowCost(11, 10));
    }
}
