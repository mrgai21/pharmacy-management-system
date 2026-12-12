using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for suppliers.</summary>
public interface ISupplierRepository
{
    Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken);

    Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
