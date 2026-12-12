namespace Pharmacy.Domain.Enums;

/// <summary>
/// What moved a patient's account (FR-CUS-01, FR-CUS-02): a sale put on credit, a payment taken at the
/// counter, a sales return that cancels part of what is owed, or a correction an administrator made.
/// </summary>
public enum CustomerCreditEntryType
{
    Invoice = 1,
    Payment = 2,
    Return = 3,
    Adjustment = 4
}

public static class CustomerCreditEntryTypeExtensions
{
    public static string ToArabic(this CustomerCreditEntryType value) => value switch
    {
        CustomerCreditEntryType.Invoice => "فاتورة آجل",
        CustomerCreditEntryType.Payment => "دفعة",
        CustomerCreditEntryType.Return => "مرتجع",
        CustomerCreditEntryType.Adjustment => "تسوية",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<CustomerCreditEntryType>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
