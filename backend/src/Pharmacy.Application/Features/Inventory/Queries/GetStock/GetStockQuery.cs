using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Inventory.Queries.GetStock;

/// <summary>
/// Stock batches, optionally narrowed to one item or branch. Expired batches are hidden by
/// default because the counter must not sell them (US-10).
/// </summary>
public sealed record GetStockQuery(
    int? ItemId,
    int? BranchId,
    bool IncludeExpired,
    int Page,
    int PageSize) : IQuery<PagedResult<StockBatchDto>>;
