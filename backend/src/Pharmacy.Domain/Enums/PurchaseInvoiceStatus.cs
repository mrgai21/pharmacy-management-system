namespace Pharmacy.Domain.Enums;

/// <summary>Lifecycle of a purchase invoice (ERD: status enum). Drafts are the "incomplete" invoices of FR-2.3.</summary>
public enum PurchaseInvoiceStatus
{
    Draft = 1,
    Completed = 2,
    Cancelled = 3
}

public static class PurchaseInvoiceStatusExtensions
{
    public static string ToArabic(this PurchaseInvoiceStatus value) => value switch
    {
        PurchaseInvoiceStatus.Draft => "غير مكتمل",
        PurchaseInvoiceStatus.Completed => "مكتمل",
        PurchaseInvoiceStatus.Cancelled => "ملغي",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<PurchaseInvoiceStatus>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
