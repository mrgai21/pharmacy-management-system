using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Returns.Queries.GetSalesReturns;

public sealed class GetSalesReturnsQueryHandler
    : IQueryHandler<GetSalesReturnsQuery, PagedResult<SalesReturnSummaryDto>>
{
    private readonly IReturnRepository _returns;

    public GetSalesReturnsQueryHandler(IReturnRepository returns) => _returns = returns;

    public async Task<Result<PagedResult<SalesReturnSummaryDto>>> HandleAsync(
        GetSalesReturnsQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var page = await _returns.SearchSalesReturnsAsync(
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            paging.NormalizedPage,
            paging.NormalizedPageSize,
            cancellationToken);

        return new PagedResult<SalesReturnSummaryDto>(
            page.Items.Select(row => new SalesReturnSummaryDto(
                row.Id,
                row.InvoiceNo,
                row.Date,
                row.CustomerName,
                row.UserName,
                row.RefundAmount,
                row.LineCount)).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
