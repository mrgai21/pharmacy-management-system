using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Returns.Queries.GetGeneralReturns;

public sealed class GetGeneralReturnsQueryHandler
    : IQueryHandler<GetGeneralReturnsQuery, PagedResult<GeneralReturnSummaryDto>>
{
    private readonly IReturnRepository _returns;

    public GetGeneralReturnsQueryHandler(IReturnRepository returns) => _returns = returns;

    public async Task<Result<PagedResult<GeneralReturnSummaryDto>>> HandleAsync(
        GetGeneralReturnsQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var page = await _returns.SearchGeneralReturnsAsync(
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            paging.NormalizedPage,
            paging.NormalizedPageSize,
            cancellationToken);

        return new PagedResult<GeneralReturnSummaryDto>(
            page.Items.Select(row => new GeneralReturnSummaryDto(
                row.Id,
                row.Date,
                row.UserName,
                row.TotalValue,
                row.NetBalance,
                row.Settled,
                row.LineCount)).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
