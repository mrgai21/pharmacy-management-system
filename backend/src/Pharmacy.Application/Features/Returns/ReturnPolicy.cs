using Pharmacy.Application.Common.Errors;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Returns;

/// <summary>
/// What the pharmacy accepts back. The rules that are fixed are here: the invoice must still stand,
/// a line cannot come back twice, and medicine from an expired batch is refunded but not resold.
/// The return window is the pharmacy's own policy, so it comes from the settings table
/// ("returns.windowDays", 0 or missing means no limit) rather than being baked into the code.
/// </summary>
public static class ReturnPolicy
{
    public const string WindowSettingKey = "returns.windowDays";

    public static int WindowDays(string? settingValue) =>
        int.TryParse(settingValue, out var days) && days > 0 ? days : 0;

    public static Error? ValidateInvoice(DateTime invoiceDate, SalesInvoiceStatus? status, int windowDays, DateTime today)
    {
        if (status == SalesInvoiceStatus.Cancelled)
        {
            return Error.Conflict("لا يمكن تسجيل مرتجع على فاتورة ملغاة.");
        }

        if (windowDays > 0 && invoiceDate.Date < today.AddDays(-windowDays))
        {
            return Error.Validation(
                "invoiceId",
                $"سياسة الاسترجاع تسمح بالمرتجع خلال {windowDays} يوماً من تاريخ الفاتورة.");
        }

        return null;
    }

    /// <summary>A credit-sale return clears outstanding debt across the account before any cash payout.</summary>
    public static (decimal DebtReduction, decimal CashRefund) SettleCreditReturn(decimal refund, decimal balance)
    {
        var reduction = Math.Min(refund, Math.Max(0m, balance));
        return (reduction, refund - reduction);
    }

    public static Error? ValidateLine(
        decimal soldBaseQuantity,
        decimal alreadyReturnedBaseQuantity,
        decimal requestedBaseQuantity,
        string lineKey)
    {
        if (requestedBaseQuantity <= 0)
        {
            return Error.Validation($"{lineKey}.quantity", "الكمية المرتجعة يجب أن تكون أكبر من صفر.");
        }

        var remaining = soldBaseQuantity - alreadyReturnedBaseQuantity;

        if (requestedBaseQuantity > remaining)
        {
            return Error.Validation(
                $"{lineKey}.quantity",
                $"لا يمكن إرجاع {requestedBaseQuantity:0.###} — المتبقي من هذا السطر {remaining:0.###}.");
        }

        return null;
    }

    /// <summary>Expired stock is taken back from the customer but never put back on the shelf.</summary>
    public static bool CanRestock(DateTime expiryDate, DateTime today) => expiryDate.Date > today.Date;
}
