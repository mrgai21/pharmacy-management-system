namespace Pharmacy.Application.Common.Abstractions;

/// <summary>A branch as a dropdown shows it.</summary>
public sealed record BranchOption(int Id, string Name);

/// <summary>Existence checks for lookups an item or a stock batch points at.</summary>
public interface IReferenceDataRepository
{
    Task<IReadOnlyList<BranchOption>> GetBranchesAsync(CancellationToken cancellationToken);

    Task<bool> CompanyExistsAsync(int companyId, CancellationToken cancellationToken);

    Task<bool> BranchExistsAsync(int branchId, CancellationToken cancellationToken);

    Task<bool> CustomerExistsAsync(int customerId, CancellationToken cancellationToken);

    /// <summary>The branch a sale falls back to when the user is not attached to one.</summary>
    Task<int?> GetDefaultBranchIdAsync(CancellationToken cancellationToken);

    /// <summary>Value of a system setting, or null when it is not set.</summary>
    Task<string?> GetSettingAsync(string key, CancellationToken cancellationToken);

    Task<IReadOnlyList<int>> FindMissingActiveIngredientIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken);
}
