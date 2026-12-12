using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Purchases.Queries.GetPurchases;

public sealed class GetPurchasesQueryHandler
    : IQueryHandler<GetPurchasesQuery, PagedResult<PurchaseSummaryDto>>
{
    private readonly IPurchaseRepository _purchases;

    public GetPurchasesQueryHandler(IPurchaseRepository purchases) => _purchases = purchases;

    public async Task<Result<PagedResult<PurchaseSummaryDto>>> HandleAsync(
        GetPurchasesQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var page = await _purchases.SearchAsync(
            new PurchaseSearchCriteria(
                string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
                paging.NormalizedPage,
                paging.NormalizedPageSize, query.SupplierId),
            cancellationToken);

        return new PagedResult<PurchaseSummaryDto>(
            page.Items.Select(row => new PurchaseSummaryDto(
                row.Id,
                row.SupplierInvoiceNo,
                row.SupplierName,
                row.InvoiceDate,
                row.BranchName,
                row.UserName,
                row.Status,
                row.Status.ToArabic(),
                row.TotalCost,
                row.LineCount)).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
