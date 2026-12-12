using Pharmacy.Application.Common.Errors;

namespace Pharmacy.Application.Features.Sales;

/// <summary>
/// A cashier may not give more discount than the limit on their account (FR-5.2). The limit is a
/// percentage of the sale before any discount, and it covers the line discounts plus the discount
/// on the whole invoice together, so a cashier cannot get around it line by line.
/// </summary>
public static class DiscountPolicy
{
    public static decimal EffectivePercent(decimal grossAmount, decimal discountAmount) =>
        grossAmount <= 0 ? 0m : Math.Round(discountAmount / grossAmount * 100m, 2);

    public static Error? Validate(decimal grossAmount, decimal discountAmount, decimal maxDiscountPercent)
    {
        if (discountAmount < 0)
        {
            return Error.Validation("discount", "قيمة الخصم لا يمكن أن تكون سالبة.");
        }

        if (discountAmount > grossAmount)
        {
            return Error.Validation("discount", "الخصم أكبر من إجمالي الفاتورة.");
        }

        var percent = EffectivePercent(grossAmount, discountAmount);

        if (percent > maxDiscountPercent)
        {
            return Error.Validation(
                "discount",
                $"نسبة الخصم {percent:0.##}% تتجاوز الحد المسموح لمستخدمك ({maxDiscountPercent:0.##}%).");
        }

        return null;
    }
}
