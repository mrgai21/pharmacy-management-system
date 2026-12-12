namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Existence checks for lookups an item or a stock batch points at.</summary>
public interface IReferenceDataRepository
{
    Task<bool> CompanyExistsAsync(int companyId, CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(int branchId, CancellationToken cancellationToken);

    Task<bool> CustomerExistsAsync(int customerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> FindMissingActiveIngredientIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken);
}
