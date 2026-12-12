namespace Pharmacy.Domain.Services;

/// <summary>Rules for the patient's credit balance and payment amounts.</summary>
public static class CustomerCreditPolicy
{
    public const decimal DefaultCreditLimit = 5_000m;

    public static bool IsValidLimit(decimal limit) =>
        limit > 0 && limit <= 9_999_999_999_999_999.99m && decimal.Round(limit, 2) == limit;

    public static decimal AvailableCredit(decimal balance, decimal creditLimit) =>
        decimal.Round(creditLimit - balance, 2);

    /// <summary>Why a charge cannot go on the account, or null when it can.</summary>
    public static string? ValidateCharge(decimal balance, decimal creditLimit, decimal charge, string customerName)
    {
        if (charge <= 0)
        {
            return null;
        }

        if (!IsValidLimit(creditLimit))
        {
            return "حد ائتمان الحساب غير صالح. حدّد حد الائتمان قبل البيع الآجل.";
        }

        var available = AvailableCredit(balance, creditLimit);

        return charge <= available
            ? null
            : $"المتاح على حساب {customerName} هو {available:0.00} ج.م فقط، والمطلوب وضعه على الحساب {charge:0.00} ج.م.";
    }

    /// <summary>What the patient hands over now, and what stays on the account until they settle it.</summary>
    public static (decimal Paid, decimal OnAccount) SplitPayment(decimal total, decimal? paidNow)
    {
        if (total <= 0)
        {
            return (0m, 0m);
        }

        var paid = paidNow ?? 0m;

        if (paid < 0)
        {
            paid = 0m;
        }

        if (paid > total)
        {
            paid = total;
        }

        return (decimal.Round(paid, 2), decimal.Round(total - paid, 2));
    }

    /// <summary>A payment has to be a real amount of money, and cannot be more than the patient owes.</summary>
    public static string? ValidatePayment(decimal amount, decimal balance) =>
        amount <= 0
            ? "قيمة الدفعة يجب أن تكون أكبر من صفر."
            : amount > balance
                ? $"المبلغ أكبر من الرصيد المستحق ({balance:0.00} ج.م)."
                : null;
}
