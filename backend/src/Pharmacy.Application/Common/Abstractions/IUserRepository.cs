using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for login accounts.</summary>
public interface IUserRepository
{
    Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken cancellationToken);

    Task<AppUser?> FindByIdAsync(int userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> GetPermissionKeysAsync(int userId, CancellationToken cancellationToken);
}
