using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Xunit;

namespace Pharmacy.Tests;

/// <summary>
/// Stock is counted in the item's base unit, so every sale line converts through the packaging
/// hierarchy. These tests pin the conversion and the cases where the hierarchy is degenerate.
/// </summary>
public sealed class UnitConversionTests
{
    private static Item BoxOfStrips() => new()
    {
        Id = 1,
        Code = "ITM-000001",
        NameAr = "باراسيتامول",
        MaxUnit = ItemUnit.Box,
        MidUnit = ItemUnit.Strip,
        MinUnit = ItemUnit.Tablet,
        MaxToMidAmount = 20,
        MidToMinAmount = 10
    };

    [Fact]
    public void Base_unit_is_one()
    {
        Assert.Equal(1, BoxOfStrips().GetBaseUnitFactor(ItemUnit.Tablet));
    }

    [Fact]
    public void Mid_unit_multiplies_by_its_ratio()
    {
        Assert.Equal(10, BoxOfStrips().GetBaseUnitFactor(ItemUnit.Strip));
    }

    [Fact]
    public void Max_unit_multiplies_by_both_ratios()
    {
        Assert.Equal(200, BoxOfStrips().GetBaseUnitFactor(ItemUnit.Box));
    }

    [Fact]
    public void Quantity_converts_to_base_units()
    {
        var item = BoxOfStrips();

        Assert.Equal(2.5m, item.ToBaseUnits(ItemUnit.Strip, 0.25m));
        Assert.Equal(50m, item.ToBaseUnits(ItemUnit.Tablet, 50m));
        Assert.Equal(400m, item.ToBaseUnits(ItemUnit.Box, 2m));
    }

    [Fact]
    public void A_unit_the_item_does_not_use_is_rejected()
    {
        Assert.Null(BoxOfStrips().GetBaseUnitFactor(ItemUnit.Bottle));

        Assert.Throws<InvalidOperationException>(() => BoxOfStrips().ToBaseUnits(ItemUnit.Bottle, 1m));
    }

    [Fact]
    public void A_single_unit_item_sells_in_that_unit_only()
    {
        var item = new Item
        {
            Code = "ITM-000009",
            NameAr = "جهاز",
            MaxUnit = ItemUnit.Unit,
            MidUnit = ItemUnit.Unit,
            MinUnit = ItemUnit.Unit,
            MaxToMidAmount = 1,
            MidToMinAmount = 1
        };

        Assert.Equal(1, item.GetBaseUnitFactor(ItemUnit.Unit));
        Assert.Equal(1, item.SellableUnits().Count);
    }

    [Fact]
    public void A_carton_of_boxes_of_tubes_converts_through_both_levels()
    {
        var item = new Item
        {
            Code = "ITM-000007",
            NameAr = "كريم",
            MaxUnit = ItemUnit.Carton,
            MidUnit = ItemUnit.Box,
            MinUnit = ItemUnit.Tube,
            MaxToMidAmount = 24,
            MidToMinAmount = 1
        };

        Assert.Equal(1, item.GetBaseUnitFactor(ItemUnit.Box));
        Assert.Equal(24, item.GetBaseUnitFactor(ItemUnit.Carton));
    }
}
