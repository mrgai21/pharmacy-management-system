using Pharmacy.Domain.Entities;
using Xunit;

namespace Pharmacy.Tests;

/// <summary>
/// The second guard: the domain method itself refuses to dispense a scheduled medicine without a
/// matching prescription, so the rule still holds for any caller that forgets to validate.
/// </summary>
public sealed class SalesInvoiceItemRuleTests
{
    private static Item PrescriptionOnlyItem() => new()
    {
        Id = 3,
        Code = "ITM-000003",
        NameAr = "أموكسيل 500 مجم كبسول",
        RequiresPrescription = true
    };

    private static SalesInvoiceItem Line(Item item, Prescription? prescription = null) => new()
    {
        Id = 1,
        ItemId = item.Id,
        Item = item,
        Quantity = 2,
        UnitPrice = 10m,
        Subtotal = 20m,
        Prescription = prescription,
        PrescriptionId = prescription?.Id
    };

    [Fact]
    public void Dispensing_without_a_prescription_throws()
    {
        var exception = Assert.Throws<PrescriptionRequiredException>(() => Line(PrescriptionOnlyItem()).EnsureDispensable());

        Assert.Equal(PrescriptionRequiredReason.Missing, exception.Reason);
        Assert.Equal(3, exception.ItemId);
    }

    [Fact]
    public void Dispensing_with_a_prescription_for_another_item_throws()
    {
        var prescription = new Prescription { Id = 7, ItemId = 99, PrescriptionImagePath = "x.jpg" };

        var exception = Assert.Throws<PrescriptionRequiredException>(
            () => Line(PrescriptionOnlyItem(), prescription).EnsureDispensable());

        Assert.Equal(PrescriptionRequiredReason.MismatchedItem, exception.Reason);
    }

    [Fact]
    public void Dispensing_with_a_matching_prescription_is_allowed()
    {
        var item = PrescriptionOnlyItem();
        var prescription = new Prescription { Id = 7, ItemId = item.Id, PrescriptionImagePath = "x.jpg" };

        var line = Line(item, prescription);

        Assert.True(line.IsDispensable);
        line.EnsureDispensable();
    }

    [Fact]
    public void Ordinary_items_need_no_prescription()
    {
        var item = new Item { Id = 1, Code = "ITM-000001", NameAr = "باراسيتامول", RequiresPrescription = false };

        var line = Line(item);

        Assert.False(line.RequiresPrescription);
        line.EnsureDispensable();
    }
}
