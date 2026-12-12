using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class SupplierRepository : ISupplierRepository
{
    private readonly PharmacyDbContext _db;

    public SupplierRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken) =>
        await _db.Suppliers
            .AsNoTracking()
            .Where(supplier => supplier.IsActive)
            .OrderBy(supplier => supplier.Name)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Supplier>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct)
    {
        var query = _db.Suppliers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.Name.Contains(search) || s.Code.Contains(search) ||
                (s.Phone1 != null && s.Phone1.Contains(search)) || (s.Phone2 != null && s.Phone2.Contains(search)));
        var count = await query.CountAsync(ct);
        var rows = await query.OrderBy(s => s.Name).ThenBy(s => s.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<Supplier>(rows, page, pageSize, count);
    }

    public Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct) =>
        _db.Suppliers.AnyAsync(s => s.Code.ToUpper() == code && s.Id != exceptId, ct);

    public void Add(Supplier supplier) => _db.Suppliers.Add(supplier);

    public Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.Suppliers.FirstOrDefaultAsync(supplier => supplier.Id == id, cancellationToken);
}
