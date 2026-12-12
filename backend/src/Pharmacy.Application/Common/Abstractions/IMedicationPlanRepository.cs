using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for the patients' medication plans.</summary>
public interface IMedicationPlanRepository
{
    /// <summary>The plans, newest first, optionally for one patient, with the patient and the item loaded.</summary>
    Task<IReadOnlyList<MedicationPlan>> ListAsync(int? customerId, CancellationToken cancellationToken);

    Task<MedicationPlan?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Customer?> GetCustomerAsync(int id, CancellationToken cancellationToken);

    Task<Item?> GetItemAsync(int id, CancellationToken cancellationToken);

    void Add(MedicationPlan plan);
}
