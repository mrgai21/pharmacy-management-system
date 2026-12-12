using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly PharmacyDbContext _db;

    public UserRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<UserListRow>> ListAsync(CancellationToken cancellationToken) =>
        await _db.AppUsers
            .AsNoTracking()
            .OrderBy(user => user.Id)
            .Select(user => new UserListRow(
                user.Id,
                user.UserName,
                user.Employee != null ? user.Employee.FullName : user.UserName,
                user.Role,
                user.Employee != null ? user.Employee.JobTitle : null,
                user.Employee != null && user.Employee.Branch != null ? user.Employee.Branch.Name : null,
                user.MaxDiscountPercent,
                user.IsActive))
            .ToListAsync(cancellationToken);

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

    public async Task<IReadOnlyList<string>> GetPermissionKeysAsync(
        int userId,
        CancellationToken cancellationToken) =>
        await _db.UserPermissions
            .Where(p => p.UserId == userId)
            .Select(p => p.Permission.Key)
            .OrderBy(k => k)
            .ToListAsync(cancellationToken);
}
