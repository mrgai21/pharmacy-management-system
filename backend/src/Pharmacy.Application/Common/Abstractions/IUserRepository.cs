using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A row of the staff table.</summary>
public sealed record UserListRow(
    int Id,
    string UserName,
    string DisplayName,
    UserRole Role,
    string? JobTitle,
    string? BranchName,
    decimal MaxDiscountPercent,
    bool IsActive);

/// <summary>Persistence for login accounts.</summary>
public interface IUserRepository
{
    Task<IReadOnlyList<UserListRow>> ListAsync(CancellationToken cancellationToken);

    Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken cancellationToken);

    Task<AppUser?> FindByIdAsync(int userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetPermissionKeysAsync(int userId, CancellationToken cancellationToken);
}
