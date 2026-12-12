using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for prescription records.</summary>
public interface IPrescriptionRepository
{
    Task<Prescription?> GetByIdAsync(int id, CancellationToken cancellationToken);

    void Add(Prescription prescription);
}
