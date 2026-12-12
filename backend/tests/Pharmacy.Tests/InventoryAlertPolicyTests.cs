using Pharmacy.Application.Features.Inventory.Alerts;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Tests;

public sealed class InventoryAlertPolicyTests
{
    private static readonly DateTime Today = new(2026, 12, 12);

    [Fact]
    public void Reorder_only_fills_the_gap_to_minimum()
    {
        Assert.Equal(7.25m, InventoryAlertPolicy.ReorderToMinimum(2.75m, 10));
        Assert.Equal(0m, InventoryAlertPolicy.ReorderToMinimum(10m, 10));
        Assert.Equal(0m, InventoryAlertPolicy.ReorderToMinimum(11m, 10));
    }

    [Fact]
    public void Expiry_rules_match_sellable_dates_and_include_the_last_warning_day()
    {
        Assert.Equal(InventoryAlertKind.Expired, InventoryAlertPolicy.ClassifyExpiry(2, Today.AddDays(-1), Today, 90));
        Assert.Equal(InventoryAlertKind.NearExpiry, InventoryAlertPolicy.ClassifyExpiry(2, Today, Today, 90));
        Assert.Equal(InventoryAlertKind.NearExpiry, InventoryAlertPolicy.ClassifyExpiry(2, Today.AddDays(90), Today, 90));
        Assert.Null(InventoryAlertPolicy.ClassifyExpiry(0, Today, Today, 90));
        Assert.Null(InventoryAlertPolicy.ClassifyExpiry(2, Today.AddDays(91), Today, 90));
    }
}
