using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class ReferenceDataRepository : IReferenceDataRepository
{
    private readonly PharmacyDbContext _db;

    public ReferenceDataRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<BranchOption>> GetBranchesAsync(CancellationToken cancellationToken) =>
        await _db.Branches
            .AsNoTracking()
            .OrderBy(branch => branch.Id)
            .Select(branch => new BranchOption(branch.Id, branch.Name))
            .ToListAsync(cancellationToken);

    public Task<bool> CompanyExistsAsync(int companyId, CancellationToken cancellationToken) =>
        _db.Companies.AnyAsync(c => c.Id == companyId, cancellationToken);

    public Task<bool> BranchExistsAsync(int branchId, CancellationToken cancellationToken) =>
        _db.Branches.AnyAsync(b => b.Id == branchId, cancellationToken);

    public Task<bool> CustomerExistsAsync(int customerId, CancellationToken cancellationToken) =>
        _db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken);

    public async Task<int?> GetDefaultBranchIdAsync(CancellationToken cancellationToken) =>
        await _db.Branches
            .Where(branch => branch.IsActive)
            .OrderBy(branch => branch.Id)
            .Select(branch => (int?)branch.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<string?> GetSettingAsync(string key, CancellationToken cancellationToken) =>
        await _db.Settings
            .Where(setting => setting.Key == key)
            .Select(setting => setting.Value)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<int>> FindMissingActiveIngredientIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        var found = await _db.ActiveIngredients
            .Where(a => ids.Contains(a.Id))
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);

        return ids.Where(id => !found.Contains(id)).ToList();
    }
}
