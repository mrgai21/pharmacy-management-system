namespace Pharmacy.Application.Features.Users;

/// <summary>
/// The rules for a staff account: a usable login name and password, a discount ceiling that means
/// something, permissions that exist, and never removing the last administrator the pharmacy has.
/// </summary>
public static class UserAccountPolicy
{
    public const int MinUserNameLength = 3;
    public const int MaxUserNameLength = 60;
    public const int MinPasswordLength = 8;

    public static bool IsValidUserName(string? userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            return false;
        }

        var trimmed = userName.Trim();

        return trimmed.Length is >= MinUserNameLength and <= MaxUserNameLength
               && trimmed.All(character => char.IsLetterOrDigit(character) || character is '.' or '_' or '-');
    }

    /// <summary>The problem with a password, or null when it is usable.</summary>
    public static string? PasswordProblem(string? password) =>
        string.IsNullOrWhiteSpace(password)
            ? "كلمة المرور مطلوبة."
            : password.Length < MinPasswordLength
                ? $"كلمة المرور يجب أن تكون {MinPasswordLength} أحرف على الأقل."
                : null;

    public static string? DiscountProblem(decimal maxDiscountPercent) =>
        maxDiscountPercent is < 0m or > 100m
            ? "حد الخصم يجب أن يكون بين 0 و100 بالمئة."
            : null;

    /// <summary>Permission keys the catalog does not know, so a typo cannot silently grant nothing.</summary>
    public static IReadOnlyList<string> UnknownPermissions(
        IReadOnlyList<string>? requested,
        IReadOnlyCollection<string> known) =>
        (requested ?? [])
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Select(key => key.Trim())
            .Where(key => !known.Contains(key, StringComparer.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>
    /// True when this change would leave the pharmacy without an active administrator. The account
    /// being changed counts only if it stays an active administrator after the change.
    /// </summary>
    public static bool LeavesNoAdministrator(int otherActiveAdministrators, bool staysActiveAdministrator) =>
        !staysActiveAdministrator && otherActiveAdministrators == 0;
}
