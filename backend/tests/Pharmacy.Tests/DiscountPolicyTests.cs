using Pharmacy.Application.Features.Sales;
using Xunit;

namespace Pharmacy.Tests;

/// <summary>
/// A cashier cannot give more discount than the limit on their account, and the limit covers the
/// line discounts and the invoice discount together.
/// </summary>
public sealed class DiscountPolicyTests
{
    [Fact]
    public void A_discount_inside_the_limit_passes()
    {
        Assert.Null(DiscountPolicy.Validate(grossAmount: 100m, discountAmount: 5m, maxDiscountPercent: 10m));
    }

    [Fact]
    public void A_discount_exactly_on_the_limit_passes()
    {
        Assert.Null(DiscountPolicy.Validate(grossAmount: 200m, discountAmount: 20m, maxDiscountPercent: 10m));
    }

    [Fact]
    public void A_discount_over_the_limit_is_refused()
    {
        var error = DiscountPolicy.Validate(grossAmount: 100m, discountAmount: 15m, maxDiscountPercent: 10m);

        Assert.NotNull(error);
        Assert.Equal("discount", Assert.Single(error!.ValidationErrors!).Key);
        Assert.Contains("10", error.Message);
    }

    [Fact]
    public void A_negative_discount_is_refused()
    {
        Assert.NotNull(DiscountPolicy.Validate(100m, -1m, 10m));
    }

    [Fact]
    public void A_discount_larger_than_the_invoice_is_refused()
    {
        Assert.NotNull(DiscountPolicy.Validate(100m, 101m, 100m));
    }

    [Fact]
    public void A_cashier_with_no_discount_right_cannot_discount()
    {
        Assert.NotNull(DiscountPolicy.Validate(100m, 1m, 0m));
        Assert.Null(DiscountPolicy.Validate(100m, 0m, 0m));
    }

    [Theory]
    [InlineData(100, 5, 5)]
    [InlineData(250, 25, 10)]
    [InlineData(0, 0, 0)]
    public void Effective_percent_is_relative_to_the_gross_amount(decimal gross, decimal discount, decimal expected)
    {
        Assert.Equal(expected, DiscountPolicy.EffectivePercent(gross, discount));
    }
}
