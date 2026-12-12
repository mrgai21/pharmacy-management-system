using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Inventory.Queries.GetStock;

public sealed class GetStockQueryHandler : IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>>
{
    private readonly IInventoryStockRepository _stock;
    private readonly IDateTimeProvider _clock;

    public GetStockQueryHandler(IInventoryStockRepository stock, IDateTimeProvider clock)
    {
        _stock = stock;
        _clock = clock;
    }

    public async Task<Result<PagedResult<StockBatchDto>>> HandleAsync(
        GetStockQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var stockQuery = new StockQuery(
            query.ItemId,
            query.BranchId,
            query.IncludeExpired,
            paging.NormalizedPage,
            paging.NormalizedPageSize);

        var batches = await _stock.GetBatchesAsync(stockQuery, cancellationToken);
        var total = await _stock.CountAsync(stockQuery, cancellationToken);

        var now = _clock.UtcNow;

        var dto = new PagedResult<StockBatchDto>(
            batches.Select(b => b.ToDto(now)).ToList(),
            stockQuery.Page,
            stockQuery.PageSize,
            total);

        return dto;
    }
}
