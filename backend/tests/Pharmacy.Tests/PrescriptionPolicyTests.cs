using Pharmacy.Application.Features.Sales;
using Pharmacy.Domain.Entities;
using Xunit;

namespace Pharmacy.Tests;

/// <summary>
/// The rule the pharmacy asked for: a scheduled (prescription-only) medicine cannot be sold without
/// a prescription for that same item. These tests pin the behaviour of the validator the sale slice
/// calls before it saves an invoice.
/// </summary>
public sealed class PrescriptionPolicyTests
{
    private static Item PrescriptionOnlyItem(int id = 3) => new()
    {
        Id = id,
        Code = $"ITM-{id:D6}",
        NameAr = "أموكسيل 500 مجم كبسول",
        RequiresPrescription = true
    };

    private static Item OverTheCounterItem(int id = 1) => new()
    {
        Id = id,
        Code = $"ITM-{id:D6}",
        NameAr = "باراسيتامول 500 مجم أقراص",
        RequiresPrescription = false
    };

    private static Prescription PrescriptionFor(int itemId, int customerId = 1) => new()
    {
        Id = 10,
        ItemId = itemId,
        CustomerId = customerId,
        PrescriptionImagePath = "prescriptions/2026/12/abc.jpg",
        DispensedByUserId = 1,
        DispensedAt = new DateTime(2026, 12, 12, 9, 0, 0, DateTimeKind.Utc)
    };

    [Fact]
    public void Prescription_only_item_without_prescription_is_rejected()
    {
        var error = PrescriptionPolicy.ValidateLine(PrescriptionOnlyItem(), null, 0);

        Assert.NotNull(error);
        Assert.Equal("items[0].prescriptionId", Assert.Single(error!.ValidationErrors!).Key);
        Assert.Contains("يُصرف بروشتة فقط", error.Message);
    }

    [Fact]
    public void Prescription_for_a_different_item_is_rejected()
    {
        var error = PrescriptionPolicy.ValidateLine(
            PrescriptionOnlyItem(id: 3),
            PrescriptionFor(itemId: 5),
            lineIndex: 2);

        Assert.NotNull(error);
        Assert.Equal("items[2].prescriptionId", Assert.Single(error!.ValidationErrors!).Key);
        Assert.Contains("تخص صنفاً آخر", error.Message);
    }

    [Fact]
    public void Prescription_for_the_same_item_is_accepted()
    {
        var error = PrescriptionPolicy.ValidateLine(PrescriptionOnlyItem(), PrescriptionFor(itemId: 3), 0);

        Assert.Null(error);
    }

    [Fact]
    public void Item_without_the_flag_needs_no_prescription()
    {
        var error = PrescriptionPolicy.ValidateLine(OverTheCounterItem(), null, 0);

        Assert.Null(error);
    }

    [Fact]
    public void Whole_sale_is_rejected_on_the_first_line_missing_a_prescription()
    {
        var lines = new List<(Item Item, Prescription? Prescription)>
        {
            (OverTheCounterItem(), null),
            (PrescriptionOnlyItem(id: 4), null),
            (PrescriptionOnlyItem(id: 5), PrescriptionFor(itemId: 5))
        };

        var result = PrescriptionPolicy.ValidateSale(lines);

        Assert.True(result.IsFailure);
        Assert.Equal("items[1].prescriptionId", Assert.Single(result.Error!.ValidationErrors!).Key);
    }

    [Fact]
    public void Whole_sale_passes_when_every_scheduled_item_has_its_prescription()
    {
        var lines = new List<(Item Item, Prescription? Prescription)>
        {
            (OverTheCounterItem(), null),
            (PrescriptionOnlyItem(id: 4), PrescriptionFor(itemId: 4))
        };

        Assert.True(PrescriptionPolicy.ValidateSale(lines).IsSuccess);
    }
}
