using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Inventory.Queries.GetStockAdjustments;

public sealed record GetStockAdjustmentsQuery(int StockId, int Page, int PageSize) : IQuery<PagedResult<StockAdjustmentDto>>;

public sealed class GetStockAdjustmentsQueryHandler(IInventoryStockRepository stock)
    : IQueryHandler<GetStockAdjustmentsQuery, PagedResult<StockAdjustmentDto>>
{
    public async Task<Result<PagedResult<StockAdjustmentDto>>> HandleAsync(GetStockAdjustmentsQuery query, CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);
        var result = await stock.GetAdjustmentsAsync(query.StockId, paging.NormalizedPage, paging.NormalizedPageSize, cancellationToken);
        return new PagedResult<StockAdjustmentDto>(result.Items.Select(entry => entry.ToDto()).ToList(), result.Page, result.PageSize, result.TotalCount);
    }
}
