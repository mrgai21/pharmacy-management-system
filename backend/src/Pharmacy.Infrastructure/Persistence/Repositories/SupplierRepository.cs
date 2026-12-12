using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class SupplierRepository : ISupplierRepository
{
    private readonly PharmacyDbContext _db;

    public SupplierRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken) =>
        await _db.Suppliers
            .AsNoTracking()
            .OrderBy(supplier => supplier.Name)
            .ToListAsync(cancellationToken);

    public Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.Suppliers.FirstOrDefaultAsync(supplier => supplier.Id == id, cancellationToken);
}
