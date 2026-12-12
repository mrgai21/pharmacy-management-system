using Pharmacy.Domain.Entities;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for suppliers.</summary>
public interface ISupplierRepository
{
    Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken);

    Task<PagedResult<Supplier>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    void Add(Supplier supplier);

    Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
