using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Items.Queries.GetItems;

public sealed class GetItemsQueryHandler : IQueryHandler<GetItemsQuery, PagedResult<ItemSummaryDto>>
{
    private readonly IItemRepository _items;

    public GetItemsQueryHandler(IItemRepository items) => _items = items;

    public async Task<Result<PagedResult<ItemSummaryDto>>> HandleAsync(
        GetItemsQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var criteria = new ItemSearchCriteria(
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            query.Category,
            query.SubCategory,
            query.IncludeSuspended,
            paging.NormalizedPage,
            paging.NormalizedPageSize);

        var page = await _items.SearchAsync(criteria, cancellationToken);

        var totals = await _items.GetTotalQuantitiesAsync(
            page.Items.Select(i => i.Id).ToList(),
            cancellationToken);

        var dto = new PagedResult<ItemSummaryDto>(
            page.Items.Select(i => i.ToSummary(totals.GetValueOrDefault(i.Id))).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);

        return dto;
    }
}
