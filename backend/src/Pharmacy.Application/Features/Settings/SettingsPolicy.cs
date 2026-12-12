namespace Pharmacy.Application.Features.Settings;

/// <summary>
/// The settings the pharmacy keeps in the database, their keys, and the limits each one has to stay
/// inside. Keeping the keys here means the screen and the code that reads a setting cannot disagree
/// about its name (FR-CFG-01, FR-CFG-02).
/// </summary>
public static class SettingsPolicy
{
    public const string PharmacyName = "pharmacy.name";
    public const string PharmacyPhone = "pharmacy.phone";
    public const string PharmacyAddress = "pharmacy.address";
    public const string ReceiptFooter = "receipt.footer";
    public const string ReturnWindowDays = "returns.windowDays";
    public const string ExpiryAlertDays = "expiry.alertDays";

    public const int DefaultExpiryAlertDays = 90;
    public const int MaxWindowDays = 365;

    /// <summary>A whole number inside 0..max, or the fallback when the stored value is not one.</summary>
    public static int Days(string? value, int fallback, int max = MaxWindowDays) =>
        int.TryParse(value, out var parsed) && parsed >= 0 && parsed <= max ? parsed : fallback;

    public static int ExpiryDays(string? value) =>
        int.TryParse(value, out var days) && days is >= 1 and <= MaxWindowDays
            ? days
            : DefaultExpiryAlertDays;

    public static Dictionary<string, string[]> Validate(
        string? pharmacyName,
        string? pharmacyPhone,
        string? pharmacyAddress,
        string? receiptFooter,
        int returnWindowDays,
        int expiryAlertDays)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(pharmacyName))
        {
            errors["pharmacyName"] = ["اسم الصيدلية مطلوب: هو ما يُطبع على الإيصال."];
        }
        else if (pharmacyName.Trim().Length > 120)
        {
            errors["pharmacyName"] = ["اسم الصيدلية أطول من 120 حرفاً."];
        }

        if (pharmacyPhone is { Length: > 30 })
        {
            errors["pharmacyPhone"] = ["رقم الهاتف أطول من 30 حرفاً."];
        }

        if (pharmacyAddress is { Length: > 300 })
        {
            errors["pharmacyAddress"] = ["العنوان أطول من 300 حرف."];
        }

        if (receiptFooter is { Length: > 300 })
        {
            errors["receiptFooter"] = ["تذييل الإيصال أطول من 300 حرف."];
        }

        if (returnWindowDays is < 0 or > MaxWindowDays)
        {
            errors["returnWindowDays"] = [$"مدة قبول المرتجع تكون بين 0 و{MaxWindowDays} يوماً. صفر يعني بلا حد."];
        }

        if (expiryAlertDays is < 1 or > MaxWindowDays)
        {
            errors["expiryAlertDays"] = [$"مدة التنبيه قبل انتهاء الصلاحية تكون بين 1 و{MaxWindowDays} يوماً."];
        }

        return errors;
    }
}
