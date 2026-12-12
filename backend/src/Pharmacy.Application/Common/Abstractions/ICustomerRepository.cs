using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for patients (the ERD's Customers table).</summary>
public interface ICustomerRepository
{
    Task<PagedResult<Customer>> SearchAsync(string? search, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>One customer with the chronic diseases recorded for them.</summary>
    Task<Customer?> GetWithConditionsAsync(int id, CancellationToken cancellationToken);

    /// <summary>Next free customer code, following the CUS-0001 pattern.</summary>
    Task<string> NextCodeAsync(CancellationToken cancellationToken);

    void Add(Customer customer);
}
