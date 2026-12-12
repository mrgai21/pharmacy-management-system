namespace Pharmacy.Application.Common.Abstractions;

/// <summary>The key/value system settings the pharmacy can change without a new build (FR-CFG-01).</summary>
public interface ISettingsRepository
{
    Task<IReadOnlyDictionary<string, string?>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Writes the value, creating the row the first time the key is used.</summary>
    Task SetAsync(string key, string? value, CancellationToken cancellationToken);
}
