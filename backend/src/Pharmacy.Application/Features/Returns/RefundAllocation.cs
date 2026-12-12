namespace Pharmacy.Application.Features.Returns;

/// <summary>
/// A sale can be discounted on the whole invoice as well as on single lines. The invoice discount is
/// stored on the invoice only, so a return that reads a line's own net amount gives back more than the
/// customer paid. These helpers split the invoice discount across the lines - largest remainder, so the
/// shares add up to the discount exactly - and pay a line back in proportion to the quantity returned,
/// never above what that line actually earned.
/// </summary>
public static class RefundAllocation
{
    /// <summary>
    /// Each line's share of the invoice discount, in the same order as the line amounts, proportional to
    /// the line's net amount. The shares add up to the discount exactly: whole piastres are handed out
    /// from the largest remainder down, so no cent is lost and no cent is invented.
    /// </summary>
    public static IReadOnlyList<decimal> AllocateInvoiceDiscount(
        decimal invoiceDiscount,
        IReadOnlyList<decimal> lineNetAmounts)
    {
        var shares = new decimal[lineNetAmounts.Count];

        if (invoiceDiscount <= 0 || lineNetAmounts.Count == 0)
        {
            return shares;
        }

        var total = lineNetAmounts.Sum();

        if (total <= 0)
        {
            return shares;
        }

        // A discount larger than the lines would make a line worth less than nothing; the sale itself
        // already refuses that, and this keeps a damaged row from paying out more than it earned.
        var discount = Math.Min(invoiceDiscount, total);
        var remainders = new decimal[shares.Length];
        var assigned = 0m;

        for (var index = 0; index < shares.Length; index++)
        {
            var exact = discount * lineNetAmounts[index] / total;
            shares[index] = Math.Floor(exact * 100m) / 100m;
            remainders[index] = exact - shares[index];
            assigned += shares[index];
        }

        var centsLeft = (int)Math.Round((discount - assigned) * 100m, MidpointRounding.AwayFromZero);
        var order = Enumerable.Range(0, shares.Length)
            .OrderByDescending(index => remainders[index])
            .ThenBy(index => index)
            .ToArray();

        for (var position = 0; centsLeft > 0; position++)
        {
            shares[order[position % order.Length]] += 0.01m;
            centsLeft--;
        }

        return shares;
    }

    /// <summary>What one line actually earned, once its share of the invoice discount is taken off.</summary>
    public static decimal PaidForLine(decimal lineNetAmount, decimal invoiceDiscountShare) =>
        Math.Max(0m, lineNetAmount - invoiceDiscountShare);

    /// <summary>
    /// The money to give back for a quantity returned now, given how much of the same line already came
    /// back. The amount is the paid value of everything returned so far minus what was already paid back,
    /// so a line returned in pieces and then returned in full pays back exactly what the line earned and
    /// never more. Quantities are in base units.
    /// </summary>
    public static decimal RefundForReturn(
        decimal paidForLine,
        decimal soldBaseQuantity,
        decimal alreadyReturnedBaseQuantity,
        decimal requestedBaseQuantity)
    {
        if (paidForLine <= 0 || soldBaseQuantity <= 0 || requestedBaseQuantity <= 0)
        {
            return 0m;
        }

        var paidBefore = Math.Round(
            paidForLine * Fraction(alreadyReturnedBaseQuantity, soldBaseQuantity),
            2,
            MidpointRounding.ToZero);
        var paidAfter = Math.Round(
            paidForLine * Fraction(alreadyReturnedBaseQuantity + requestedBaseQuantity, soldBaseQuantity),
            2,
            MidpointRounding.ToZero);

        return Math.Max(0m, Math.Min(paidAfter - paidBefore, paidForLine - paidBefore));
    }

    /// <summary>
    /// Splits one line's refund across the batch rows the quantity came back from, in proportion to each
    /// row's quantity. The rows add up to the line refund exactly: the last row takes whatever is left.
    /// </summary>
    public static IReadOnlyList<decimal> SplitRefund(decimal lineRefund, IReadOnlyList<decimal> rowQuantities)
    {
        var parts = new decimal[rowQuantities.Count];

        if (lineRefund <= 0 || rowQuantities.Count == 0)
        {
            return parts;
        }

        var total = rowQuantities.Sum();

        if (total <= 0)
        {
            parts[^1] = lineRefund;
            return parts;
        }

        var remaining = lineRefund;

        for (var index = 0; index < parts.Length; index++)
        {
            parts[index] = index == parts.Length - 1
                ? remaining
                : Math.Round(lineRefund * rowQuantities[index] / total, 2, MidpointRounding.ToZero);
            remaining -= parts[index];
        }

        return parts;
    }

    private static decimal Fraction(decimal part, decimal whole) => Math.Clamp(part / whole, 0m, 1m);
}
