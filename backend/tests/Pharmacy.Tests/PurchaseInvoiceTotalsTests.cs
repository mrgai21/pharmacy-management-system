using Pharmacy.Application.Features.Purchases;

namespace Pharmacy.Tests;

/// <summary>
/// The supplier invoice is what the pharmacy pays: lines less the discount, plus expenses and tax.
/// A free bonus quantity reaches the shelf without raising the total.
/// </summary>
public sealed class PurchaseInvoiceTotalsTests
{
    [Fact]
    public void A_plain_invoice_totals_its_lines()
    {
        var totals = PurchaseInvoiceTotals.Calculate(1000m, 0m, 0m, 0m);

        Assert.Equal(1000m, totals.Total);
        Assert.Equal(1000m, totals.SubTotal);
    }

    [Fact]
    public void The_discount_comes_off_and_expenses_and_tax_go_on()
    {
        var totals = PurchaseInvoiceTotals.Calculate(1000m, 50m, 20m, 14m);

        Assert.Equal(984m, totals.Total);
        Assert.Equal(50m, totals.Discount);
        Assert.Equal(20m, totals.Expenses);
        Assert.Equal(14m, totals.Tax);
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(1001, 0, 0)]
    [InlineData(0, -5, 0)]
    [InlineData(0, 0, -2)]
    public void An_impossible_amount_is_refused(decimal discount, decimal expenses, decimal tax) =>
        Assert.NotEmpty(PurchaseInvoiceTotals.Validate(1000m, discount, expenses, tax));

    [Fact]
    public void A_normal_invoice_passes_validation() =>
        Assert.Empty(PurchaseInvoiceTotals.Validate(1000m, 50m, 20m, 14m));

    [Fact]
    public void A_discount_equal_to_the_lines_is_allowed() =>
        Assert.Empty(PurchaseInvoiceTotals.Validate(1000m, 1000m, 0m, 0m));

    [Theory]
    [InlineData(10, 0, 1, 10)]
    [InlineData(10, 2, 1, 12)]
    [InlineData(2, 1, 12, 36)]
    [InlineData(1.5, 0.5, 10, 20)]
    public void Bonus_units_reach_the_shelf_without_changing_the_price(
        decimal quantity, decimal bonus, decimal factor, decimal expected) =>
        Assert.Equal(expected, PurchaseInvoiceTotals.StockedBaseQuantity(quantity, bonus, factor));
}
