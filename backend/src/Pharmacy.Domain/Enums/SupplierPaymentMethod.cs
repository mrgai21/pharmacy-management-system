namespace Pharmacy.Domain.Enums;

/// <summary>How a payment to a supplier left the pharmacy.</summary>
public enum SupplierPaymentMethod
{
    Cash = 1,
    BankTransfer = 2,
    Cheque = 3
}

public static class SupplierPaymentMethodExtensions
{
    public static string ToArabic(this SupplierPaymentMethod value) => value switch
    {
        SupplierPaymentMethod.Cash => "نقدي",
        SupplierPaymentMethod.BankTransfer => "تحويل بنكي",
        SupplierPaymentMethod.Cheque => "شيك",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<SupplierPaymentMethod>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
