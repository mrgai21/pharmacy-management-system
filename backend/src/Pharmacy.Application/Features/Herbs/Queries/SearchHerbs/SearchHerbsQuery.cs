using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Herbs.Queries.SearchHerbs;

/// <summary>Herbs matching a disease name, an active ingredient or the herb's own name (FR-9).</summary>
public sealed record SearchHerbsQuery(string? Term) : IQuery<IReadOnlyList<HerbSummaryDto>>;
