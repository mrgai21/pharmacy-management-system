using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Sales;

/// <summary>
/// The sale-side rule for prescription-only medicines. A sale line whose item has
/// RequiresPrescription set must carry a prescription for that same item, otherwise the whole sale
/// is refused. The point-of-sale slice calls this for every line before it saves the invoice; the
/// domain method <see cref="SalesInvoiceItem.EnsureDispensable"/> is the second guard, so the rule
/// survives a caller that forgets to validate.
/// </summary>
public static class PrescriptionPolicy
{
    public const string MissingPrescriptionMessage =
        "الصنف {0} يُصرف بروشتة فقط. أرفق صورة الروشتة قبل إتمام البيع.";

    public const string MismatchedPrescriptionMessage =
        "الروشتة المرفقة بالصنف {0} تخص صنفاً آخر.";

    /// <summary>Returns the validation error for one sale line, or null when the line may be sold.</summary>
    public static Error? ValidateLine(Item item, Prescription? prescription, int lineIndex)
    {
        if (!item.RequiresPrescription)
        {
            return null;
        }

        var field = $"items[{lineIndex}].prescriptionId";
        var name = string.IsNullOrWhiteSpace(item.NameAr) ? item.Code : item.NameAr;

        if (prescription is null)
        {
            return Error.Validation(field, string.Format(MissingPrescriptionMessage, name));
        }

        if (prescription.ItemId != item.Id)
        {
            return Error.Validation(field, string.Format(MismatchedPrescriptionMessage, name));
        }

        return null;
    }

    /// <summary>Validates a whole sale in one call, returning the first line that cannot be sold.</summary>
    public static Result ValidateSale(IEnumerable<(Item Item, Prescription? Prescription)> lines)
    {
        var index = 0;

        foreach (var (item, prescription) in lines)
        {
            var error = ValidateLine(item, prescription, index);

            if (error is not null)
            {
                return error;
            }

            index++;
        }

        return Result.Success();
    }
}
