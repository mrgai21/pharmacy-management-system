using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A row of the staff table.</summary>
public sealed record UserListRow(
    int Id,
    string UserName,
    string DisplayName,
    string? Phone,
    UserRole Role,
    string? JobTitle,
    string? BranchName,
    int? BranchId,
    decimal MaxDiscountPercent,
    bool IsActive,
    IReadOnlyList<string> PermissionKeys);

/// <summary>One right the pharmacy can grant.</summary>
public sealed record PermissionRow(string Key, string Name);

/// <summary>Persistence for login accounts.</summary>
public interface IUserRepository
{
    Task<IReadOnlyList<UserListRow>> ListAsync(CancellationToken cancellationToken);

    Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken cancellationToken);

    Task<AppUser?> FindByIdAsync(int userId, CancellationToken cancellationToken);

    /// <summary>The account with its person record and the permissions it holds, for editing.</summary>
    Task<AppUser?> FindWithPermissionsAsync(int userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetPermissionKeysAsync(int userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PermissionRow>> GetPermissionCatalogAsync(CancellationToken cancellationToken);

    Task<bool> UserNameExistsAsync(string userName, int? exceptUserId, CancellationToken cancellationToken);

    /// <summary>Active administrators other than the given account.</summary>
    Task<int> CountOtherActiveAdministratorsAsync(int userId, CancellationToken cancellationToken);

    Task AddAsync(AppUser user, CancellationToken cancellationToken);

    /// <summary>Replaces the account's grants with exactly these keys.</summary>
    Task SetPermissionsAsync(AppUser user, IReadOnlyList<string> permissionKeys, CancellationToken cancellationToken);
}
