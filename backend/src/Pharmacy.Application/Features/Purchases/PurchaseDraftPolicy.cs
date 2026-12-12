using Pharmacy.Application.Common.Errors;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Purchases;

/// <summary>
/// A draft invoice is paper until it is posted: posting it puts the lines on the shelf, and only a
/// draft can be posted or thrown away. A completed invoice is history and is never changed.
/// </summary>
public static class PurchaseDraftPolicy
{
    public static Error? ValidatePost(PurchaseInvoice invoice, DateTime today)
    {
        if (invoice.Status != PurchaseInvoiceStatus.Draft)
        {
            return Error.Conflict("هذه الفاتورة ليست مسودة، فلا يمكن ترحيلها مرة أخرى.");
        }

        if (invoice.Items.Count == 0)
        {
            return Error.Validation("lines", "المسودة بلا بنود؛ أضف بنداً واحداً على الأقل قبل الترحيل.");
        }

        var expired = invoice.Items
            .Where(line => line.ExpDate.Date <= today.Date)
            .Select(line => line.Item?.NameAr ?? $"#{line.ItemId}")
            .ToList();

        if (expired.Count > 0)
        {
            return Error.Validation(
                "lines",
                $"لا يمكن ترحيل مسودة فيها صلاحية منتهية: {string.Join("، ", expired)}.");
        }

        return null;
    }

    public static Error? ValidateDelete(PurchaseInvoiceStatus status) =>
        status == PurchaseInvoiceStatus.Draft
            ? null
            : Error.Conflict("لا يمكن حذف فاتورة مكتملة؛ سجّلها كفاتورة شراء أو اتركها كما هي.");
}
