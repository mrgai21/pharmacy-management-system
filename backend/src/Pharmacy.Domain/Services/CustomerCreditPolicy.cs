namespace Pharmacy.Domain.Services;

/// <summary>
/// The rules of a patient account (آجل): how much of the agreed limit a new charge may use, and how a
/// payment taken at the counter splits between the drawer and the rest of what the patient owes.
/// A limit of zero means the account has no ceiling, which is how the pharmacy treats the patients it
/// has known for years.
/// </summary>
public static class CustomerCreditPolicy
{
    public const decimal NoLimit = 0m;

    /// <summary>What is still available on the account; null when the account has no ceiling.</summary>
    public static decimal? AvailableCredit(decimal balance, decimal creditLimit) =>
        creditLimit <= NoLimit ? null : decimal.Round(creditLimit - balance, 2);

    /// <summary>Why a charge cannot go on the account, or null when it can.</summary>
    public static string? ValidateCharge(decimal balance, decimal creditLimit, decimal charge, string customerName)
    {
        if (charge <= 0 || creditLimit <= NoLimit)
        {
            return null;
        }

        var available = decimal.Round(creditLimit - balance, 2);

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
