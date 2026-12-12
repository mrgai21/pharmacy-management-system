using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly PharmacyDbContext _db;

    public UserRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<UserListRow>> ListAsync(CancellationToken cancellationToken)
    {
        var users = await _db.AppUsers
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Select(user => new
            {
                user.Id,
                user.UserName,
                DisplayName = user.Employee != null ? user.Employee.FullName : user.UserName,
                Phone = user.Employee != null ? user.Employee.Phone : null,
                user.Role,
                JobTitle = user.Employee != null ? user.Employee.JobTitle : null,
                BranchName = user.Employee != null && user.Employee.Branch != null ? user.Employee.Branch.Name : null,
                BranchId = user.Employee != null ? user.Employee.BranchId : null,
                user.MaxDiscountPercent,
                user.IsActive
            })
            .ToListAsync(cancellationToken);

        // Grants are read in their own query: projecting a nested collection inside a projection is not
        // something every provider translates, and a staff list is small either way.
        var grants = await _db.UserPermissions
            .AsNoTracking()
            .Select(grant => new { grant.UserId, Key = grant.Permission.Key })
            .ToListAsync(cancellationToken);

        var byUser = grants
            .GroupBy(grant => grant.UserId)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<string>)group.Select(grant => grant.Key).OrderBy(key => key).ToList());

        return users
            .Select(user => new UserListRow(
                user.Id,
                user.UserName,
                user.DisplayName,
                user.Phone,
                user.Role,
                user.JobTitle,
                user.BranchName,
                user.BranchId,
                user.MaxDiscountPercent,
                user.IsActive,
                byUser.GetValueOrDefault(user.Id) ?? []))
            .ToList();
    }

    public Task<AppUser?> FindByUserNameAsync(string userName, CancellationToken cancellationToken) =>
        _db.AppUsers
            .Include(u => u.Employee)
            .Include(u => u.Permissions)
                .ThenInclude(p => p.Permission)
            .FirstOrDefaultAsync(u => u.UserName == userName, cancellationToken);

    public Task<AppUser?> FindByIdAsync(int userId, CancellationToken cancellationToken) =>
        _db.AppUsers
            .Include(u => u.Employee)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public Task<AppUser?> FindWithPermissionsAsync(int userId, CancellationToken cancellationToken) =>
        _db.AppUsers
            .Include(u => u.Employee)
            .Include(u => u.Permissions)
                .ThenInclude(p => p.Permission)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public async Task<IReadOnlyList<string>> GetPermissionKeysAsync(
        int userId,
        CancellationToken cancellationToken) =>
        await _db.UserPermissions
            .Where(p => p.UserId == userId)
            .Select(p => p.Permission.Key)
            .OrderBy(k => k)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PermissionRow>> GetPermissionCatalogAsync(CancellationToken cancellationToken) =>
        await _db.Permissions
            .AsNoTracking()
            .OrderBy(permission => permission.Key)
            .Select(permission => new PermissionRow(permission.Key, permission.Name))
            .ToListAsync(cancellationToken);

    public Task<bool> UserNameExistsAsync(string userName, int? exceptUserId, CancellationToken cancellationToken) =>
        _db.AppUsers.AnyAsync(
            user => user.UserName == userName && (exceptUserId == null || user.Id != exceptUserId),
            cancellationToken);

    public Task<int> CountOtherActiveAdministratorsAsync(int userId, CancellationToken cancellationToken) =>
        _db.AppUsers.CountAsync(
            user => user.Id != userId && user.IsActive && user.Role == UserRole.Administrator,
            cancellationToken);

    public Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        _db.AppUsers.Add(user);
        return Task.CompletedTask;
    }

    public async Task SetPermissionsAsync(
        AppUser user,
        IReadOnlyList<string> permissionKeys,
        CancellationToken cancellationToken)
    {
        var wanted = permissionKeys
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Select(key => key.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var permissions = await _db.Permissions
            .Where(permission => wanted.Contains(permission.Key))
            .ToListAsync(cancellationToken);

        var keep = permissions.Select(permission => permission.Id).ToHashSet();

        foreach (var grant in user.Permissions.ToList())
        {
            if (!keep.Contains(grant.PermissionId))
            {
                user.Permissions.Remove(grant);
            }
        }

        var held = user.Permissions.Select(grant => grant.PermissionId).ToHashSet();

        foreach (var permission in permissions.Where(permission => !held.Contains(permission.Id)))
        {
            user.Permissions.Add(new UserPermission { Permission = permission });
        }
    }
}
