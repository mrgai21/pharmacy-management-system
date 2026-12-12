using Pharmacy.Domain.Entities;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for suppliers.</summary>
public sealed record SupplierBalanceRow(
    int SupplierId,
    string Code,
    string Name,
    string? Phone,
    bool IsActive,
    decimal PurchasesTotal,
    decimal PaymentsTotal,
    DateTime? LastPaymentDate);

public interface ISupplierRepository
{
    Task<IReadOnlyList<SupplierBalanceRow>> GetBalancesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SupplierPayment>> ListPaymentsAsync(int supplierId, CancellationToken cancellationToken);

    void AddPayment(SupplierPayment payment);

    Task<IReadOnlyList<Supplier>> ListAsync(CancellationToken cancellationToken);

    Task<PagedResult<Supplier>> SearchAsync(string? search, int page, int pageSize, CancellationToken ct);
    Task<bool> CodeExistsAsync(string code, int? exceptId, CancellationToken ct);
    void Add(Supplier supplier);

    Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
