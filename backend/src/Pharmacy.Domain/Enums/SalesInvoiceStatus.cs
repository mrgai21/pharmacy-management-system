namespace Pharmacy.Domain.Enums;

/// <summary>
/// Optional status of a sales invoice (ERD: Status enum, nullable). A completed sale becomes
/// PartiallyReturned or Returned once sales returns are recorded against it.
/// </summary>
public enum SalesInvoiceStatus
{
    Completed = 1,
    PartiallyReturned = 2,
    Returned = 3,
    Cancelled = 4
}

public static class SalesInvoiceStatusExtensions
{
    public static string ToArabic(this SalesInvoiceStatus value) => value switch
    {
        SalesInvoiceStatus.Completed => "مكتملة",
        SalesInvoiceStatus.PartiallyReturned => "مرتجع جزئي",
        SalesInvoiceStatus.Returned => "مرتجعة",
        SalesInvoiceStatus.Cancelled => "ملغاة",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<SalesInvoiceStatus>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
