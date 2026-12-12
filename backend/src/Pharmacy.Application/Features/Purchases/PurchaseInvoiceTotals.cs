namespace Pharmacy.Application.Features.Purchases;

/// <summary>What a supplier invoice adds up to, before it is stored.</summary>
public sealed record PurchaseTotals(decimal SubTotal, decimal Discount, decimal Expenses, decimal Tax, decimal Total);

/// <summary>
/// The arithmetic of a supplier invoice: the lines' cost, less the discount the supplier gave, plus
/// the expenses and the tax on the invoice. The pharmacy pays the total, not the sum of the lines, so
/// this is the only place the number is worked out.
/// </summary>
public static class PurchaseInvoiceTotals
{
    public static PurchaseTotals Calculate(decimal subTotal, decimal discount, decimal expenses, decimal tax) =>
        new(
            decimal.Round(subTotal, 2),
            decimal.Round(discount, 2),
            decimal.Round(expenses, 2),
            decimal.Round(tax, 2),
            decimal.Round(subTotal - discount + expenses + tax, 2));

    /// <summary>Problems with the three invoice-level amounts, keyed for the form.</summary>
    public static Dictionary<string, string[]> Validate(decimal subTotal, decimal discount, decimal expenses, decimal tax)
    {
        var errors = new Dictionary<string, string[]>();

        if (discount < 0)
        {
            errors["discount"] = ["خصم الفاتورة لا يكون بالسالب."];
        }
        else if (discount > subTotal)
        {
            errors["discount"] = ["خصم الفاتورة أكبر من قيمة البنود."];
        }

        if (expenses < 0)
        {
            errors["expenses"] = ["مصاريف الفاتورة لا تكون بالسالب."];
        }

        if (tax < 0)
        {
            errors["tax"] = ["ضريبة الفاتورة لا تكون بالسالب."];
        }

        return errors;
    }

    /// <summary>
    /// What actually reaches the shelf: the paid quantity plus the free bonus units, in base units.
    /// The bonus is free, so it lowers the cost of each unit rather than raising the invoice total.
    /// </summary>
    public static decimal StockedBaseQuantity(decimal quantity, decimal bonusQuantity, decimal factor) =>
        decimal.Round((quantity + bonusQuantity) * factor, 3);
}
