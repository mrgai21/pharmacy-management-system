using Pharmacy.Application.Features.Returns;

namespace Pharmacy.Application.Features.Reports;

/// <summary>One sale line as the reports read it, with the discount its invoice carries as a whole.</summary>
public sealed record ItemSaleLine(
    int InvoiceId,
    int LineId,
    string ItemNameAr,
    decimal Quantity,
    decimal Subtotal,
    decimal InvoiceLevelDiscount);

public sealed record ItemRevenueRow(string ItemNameAr, decimal Quantity, decimal Revenue);

/// <summary>
/// Item revenue as the customer paid it: a line's own net amount minus its share of the discount taken
/// on the whole invoice. Adding the line amounts alone makes the item rows add up to more than the sales
/// total whenever an invoice is discounted as a whole.
/// </summary>
public static class ItemRevenue
{
    public static IReadOnlyList<ItemRevenueRow> TopItems(IEnumerable<ItemSaleLine> lines, int take)
    {
        var rows = lines.ToList();
        var revenueByLine = new Dictionary<int, decimal>();

        foreach (var invoice in rows.GroupBy(row => row.InvoiceId))
        {
            var ordered = invoice.OrderBy(row => row.LineId).ToList();
            var shares = RefundAllocation.AllocateInvoiceDiscount(
                ordered[0].InvoiceLevelDiscount,
                ordered.Select(row => row.Subtotal).ToList());

            for (var index = 0; index < ordered.Count; index++)
            {
                revenueByLine[ordered[index].LineId] =
                    RefundAllocation.PaidForLine(ordered[index].Subtotal, shares[index]);
            }
        }

        return rows
            .GroupBy(row => row.ItemNameAr)
            .Select(group => new ItemRevenueRow(
                group.Key,
                group.Sum(row => row.Quantity),
                group.Sum(row => revenueByLine[row.LineId])))
            .OrderByDescending(row => row.Revenue)
            .ThenBy(row => row.ItemNameAr)
            .Take(take)
            .ToList();
    }
}
