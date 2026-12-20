using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Reports;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Tests;

/// <summary>
/// The copy that goes online has to say the same thing as the reports on the counter: net sales after
/// returns, and a drawer figure that includes the shift still open.
/// </summary>
public sealed class FinancialSnapshotBuilderTests
{
    private static readonly DateTime Now = new(2026, 12, 20, 9, 0, 0, DateTimeKind.Utc);

    private static FinancialSnapshot Build(FinancialSnapshotBuilder.DrawerFigures drawer) =>
        FinancialSnapshotBuilder.Build(
            null,
            Now,
            Now.AddDays(-29),
            Now,
            new FinancialSnapshotBuilder.SalesFigures(84, 12500.50m, 300m, 8000m, 3000m, 1500.50m, 250m),
            new FinancialSnapshotBuilder.PurchaseFigures(42000m, 5, 17500.25m, 2),
            drawer,
            [],
            [],
            [],
            [],
            []);

    [Fact]
    public void Net_sales_are_the_sales_after_the_returns()
    {
        var snapshot = Build(new FinancialSnapshotBuilder.DrawerFigures(0m, 0m, 0));

        Assert.Equal(12200.50m, snapshot.NetSalesTotal);
        Assert.Equal(12500.50m, snapshot.SalesTotal);
    }

    [Fact]
    public void The_drawer_adds_the_closed_shifts_to_the_open_one()
    {
        var closed = new[]
        {
            new Shift { ExpectedCash = 1000m, CountedCash = 980m },
            new Shift { ExpectedCash = 500m, CountedCash = 500m }
        };

        var open = new Shift { OpeningCash = 200m, ExpectedCash = 750m };

        var drawer = FinancialSnapshotBuilder.Drawer(closed, open);

        Assert.Equal(2250m, drawer.Expected);
        Assert.Equal(2230m, drawer.Counted);
        Assert.Equal(3, drawer.ShiftCount);
    }

    [Fact]
    public void An_open_shift_without_an_expected_figure_falls_back_to_its_opening_cash()
    {
        var drawer = FinancialSnapshotBuilder.Drawer([], new Shift { OpeningCash = 300m });

        Assert.Equal(300m, drawer.Expected);
        Assert.Equal(300m, drawer.Counted);
        Assert.Equal(0m, drawer.Expected - drawer.Counted);
    }

    [Theory]
    [InlineData("sale", "بيع")]
    [InlineData("purchase", "شراء")]
    [InlineData("return", "مرتجع")]
    [InlineData("shift", "وردية")]
    public void Every_kind_of_movement_has_a_word_the_owner_reads(string kind, string label)
    {
        Assert.Equal(label, FinancialSnapshotBuilder.OperationLabel(kind));
    }

    [Fact]
    public void A_line_at_or_under_its_minimum_is_low()
    {
        Assert.True(FinancialSnapshotBuilder.IsLow(10m, 10m));
        Assert.True(FinancialSnapshotBuilder.IsLow(4m, 10m));
        Assert.False(FinancialSnapshotBuilder.IsLow(11m, 10m));
    }

    [Fact]
    public void A_short_drawer_reads_as_a_negative_difference()
    {
        var snapshot = Build(new FinancialSnapshotBuilder.DrawerFigures(2250m, 2230m, 3));

        Assert.Equal(-20m, snapshot.DrawerDifference);
    }
}
