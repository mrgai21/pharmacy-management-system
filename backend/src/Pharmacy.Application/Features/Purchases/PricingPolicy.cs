using Pharmacy.Application.Common.Errors;

namespace Pharmacy.Application.Features.Purchases;

/// <summary>
/// The selling price a pharmacist sets from the purchase screen. The price has to be a real price, and
/// a price under the cost is allowed on purpose (clearance, a supplier's offer) but never silently: the
/// screen shows it as a loss, so the rule lives here and not in the form.
/// </summary>
public static class PricingPolicy
{
    public static Error? Validate(decimal sellPrice)
    {
        if (sellPrice <= 0)
        {
            return Error.Validation("sellPrice", "سعر البيع يجب أن يكون أكبر من صفر.");
        }

        if (sellPrice > 1_000_000m)
        {
            return Error.Validation("sellPrice", "سعر البيع أكبر من أي سعر معقول.");
        }

        return null;
    }

    /// <summary>True when selling at this price loses money against the invoice's cost.</summary>
    public static bool IsBelowCost(decimal sellPrice, decimal costPerUnit) => sellPrice < costPerUnit;
}
