namespace Pharmacy.Domain.Enums;

/// <summary>
/// Role of an application user (ERD: role enum on AppUser). Finer-grained rights are the
/// Permission / UserPermission tables; the role is the coarse bucket used for JWT role claims.
/// </summary>
public enum UserRole
{
    Administrator = 1,
    Pharmacist = 2,
    Cashier = 3,
    Supervisor = 4
}

public static class UserRoleExtensions
{
    public static string ToArabic(this UserRole value) => value switch
    {
        UserRole.Administrator => "مدير النظام",
        UserRole.Pharmacist => "صيدلي",
        UserRole.Cashier => "كاشير",
        UserRole.Supervisor => "مشرف",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<UserRole>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
