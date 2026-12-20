namespace Pharmacy.Application.Features.Reports;

/// <summary>
/// The owner's online login is created once, during setup, by whoever installs the pharmacy: a user name
/// and a password that belong to the owner alone. It is never a staff login and there is no sign-up page.
/// </summary>
public static class OwnerAccountPolicy
{
    public const int MinimumPasswordLength = 10;

    public static IReadOnlyDictionary<string, string[]> Validate(string? userName, string? password)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(userName) || userName.Trim().Length < 3)
        {
            errors["userName"] = ["اسم المستخدم لازم 3 حروف على الأقل."];
        }

        if (string.IsNullOrEmpty(password) || password.Length < MinimumPasswordLength)
        {
            errors["password"] = [$"كلمة المرور لازم {MinimumPasswordLength} حروف على الأقل."];
        }

        return errors;
    }
}
