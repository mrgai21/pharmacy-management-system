using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Herbs.Queries.SearchHerbs;

public sealed class SearchHerbsQueryHandler : IQueryHandler<SearchHerbsQuery, IReadOnlyList<HerbSummaryDto>>
{
    private const int MaxResults = 40;

    private readonly IHerbRepository _herbs;

    public SearchHerbsQueryHandler(IHerbRepository herbs) => _herbs = herbs;

    public async Task<Result<IReadOnlyList<HerbSummaryDto>>> HandleAsync(
        SearchHerbsQuery query,
        CancellationToken cancellationToken) =>
        (await _herbs.SearchAsync(query.Term, MaxResults, cancellationToken)).ToList();
}
