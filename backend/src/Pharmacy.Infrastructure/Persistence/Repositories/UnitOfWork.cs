using Pharmacy.Application.Common.Abstractions;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly PharmacyDbContext _db;

    public UnitOfWork(PharmacyDbContext db) => _db = db;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
