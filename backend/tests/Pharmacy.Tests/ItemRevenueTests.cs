using Pharmacy.Application.Features.Reports;

namespace Pharmacy.Tests;

/// <summary>
/// The reports have to add up to what the pharmacy actually took. An item's revenue carries its share of
/// any discount given on the whole invoice, so the item rows never add up to more than the sales total.
/// </summary>
public sealed class ItemRevenueTests
{
    [Fact]
    public void Item_revenue_carries_its_share_of_the_invoice_discount()
    {
        var rows = ItemRevenue.TopItems(
            [
                new ItemSaleLine(1, 10, "باراسيتامول", 10, 600m, 100m),
                new ItemSaleLine(1, 11, "بروفين", 10, 400m, 100m)
            ],
            10);

        Assert.Equal(540m, rows.Single(row => row.ItemNameAr == "باراسيتامول").Revenue);
        Assert.Equal(360m, rows.Single(row => row.ItemNameAr == "بروفين").Revenue);
        Assert.Equal(900m, rows.Sum(row => row.Revenue));
    }

    [Fact]
    public void The_item_rows_add_up_to_the_invoice_totals()
    {
        var lines = new List<ItemSaleLine>
        {
            new(1, 10, "أ", 2, 100m, 20m),
            new(1, 11, "ب", 1, 50m, 20m),
            new(2, 12, "أ", 3, 300m, 0m),
            new(3, 13, "ج", 1, 33.33m, 10m)
        };

        var rows = ItemRevenue.TopItems(lines, 10);
        var expected = lines.Sum(line => line.Subtotal)
            - lines.Select(line => line.InvoiceId).Distinct()
                .Sum(id => lines.First(line => line.InvoiceId == id).InvoiceLevelDiscount);

        Assert.Equal(expected, rows.Sum(row => row.Revenue));
    }

    [Fact]
    public void The_same_item_sold_on_two_invoices_is_one_row()
    {
        var rows = ItemRevenue.TopItems(
            [
                new ItemSaleLine(1, 10, "أ", 2, 100m, 0m),
                new ItemSaleLine(2, 20, "أ", 3, 150m, 0m)
            ],
            10);

        Assert.Single(rows);
        Assert.Equal(5m, rows[0].Quantity);
        Assert.Equal(250m, rows[0].Revenue);
    }

    [Fact]
    public void The_biggest_items_come_first_and_the_list_is_limited()
    {
        var rows = ItemRevenue.TopItems(
            [
                new ItemSaleLine(1, 10, "صغير", 1, 10m, 0m),
                new ItemSaleLine(1, 11, "كبير", 1, 500m, 0m),
                new ItemSaleLine(1, 12, "وسط", 1, 100m, 0m)
            ],
            2);

        Assert.Equal(["كبير", "وسط"], rows.Select(row => row.ItemNameAr));
    }

    [Fact]
    public void An_invoice_without_a_discount_keeps_its_line_amounts()
    {
        var rows = ItemRevenue.TopItems([new ItemSaleLine(1, 10, "أ", 4, 240m, 0m)], 10);

        Assert.Equal(240m, rows[0].Revenue);
    }
}
