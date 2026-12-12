using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for prescription records.</summary>
/// <summary>A row of the prescriptions table, with the patient and the item already named.</summary>
public sealed record PrescriptionListRow(
    int Id,
    string ItemNameAr,
    string CustomerName,
    string CustomerPhone,
    DateTime DispensedAt,
    string DispensedByName,
    string? Notes,
    bool IsAttachedToSale);

public interface IPrescriptionRepository
{
    Task<PagedResult<PrescriptionListRow>> SearchAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken);
    Task<Prescription?> GetByIdAsync(int id, CancellationToken cancellationToken);

    void Add(Prescription prescription);
}
