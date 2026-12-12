using Pharmacy.Application.DTOs.Herbs;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for the herbal monographs and the diseases they are used for.</summary>
public interface IHerbRepository
{
    /// <summary>
    /// Herbs whose name, constituents or linked disease matches the term. Matching is done in memory
    /// after normalising Arabic, because SQL cannot fold alef and ya forms for us.
    /// </summary>
    Task<IReadOnlyList<HerbSummaryDto>> SearchAsync(string? term, int take, CancellationToken cancellationToken);

    Task<HerbDto?> GetAsync(int monographId, CancellationToken cancellationToken);
}
