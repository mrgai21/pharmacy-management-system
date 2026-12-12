namespace Pharmacy.Domain.Enums;

/// <summary>Movement of cash in or out of the drawer during a shift (ERD: Type enum).</summary>
public enum CashDrawerTransactionType
{
    Sale = 1,
    Refund = 2,
    Expense = 3,
    Deposit = 4,
    Withdrawal = 5,
    Handover = 6,
    Receipt = 7
}

public static class CashDrawerTransactionTypeExtensions
{
    public static string ToArabic(this CashDrawerTransactionType value) => value switch
    {
        CashDrawerTransactionType.Sale => "بيع",
        CashDrawerTransactionType.Refund => "مرتجع",
        CashDrawerTransactionType.Expense => "مصروف",
        CashDrawerTransactionType.Deposit => "إيداع",
        CashDrawerTransactionType.Withdrawal => "سحب",
        CashDrawerTransactionType.Handover => "تسليم درج",
        CashDrawerTransactionType.Receipt => "تحصيل حساب عميل",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<CashDrawerTransactionType>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
