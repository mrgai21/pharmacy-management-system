using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.Queries.GetSales;

public sealed class GetSalesQueryHandler : IQueryHandler<GetSalesQuery, PagedResult<SaleSummaryDto>>
{
    private readonly ISalesRepository _sales;

    public GetSalesQueryHandler(ISalesRepository sales) => _sales = sales;

    public async Task<Result<PagedResult<SaleSummaryDto>>> HandleAsync(
        GetSalesQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var criteria = new SalesSearchCriteria(
            query.From,
            query.To,
            query.PaymentType,
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            paging.NormalizedPage,
            paging.NormalizedPageSize);

        var page = await _sales.SearchAsync(criteria, cancellationToken);

        var dto = new PagedResult<SaleSummaryDto>(
            page.Items.Select(row => new SaleSummaryDto(
                row.Id,
                row.InvoiceNo,
                row.InvoiceDate,
                row.CustomerName,
                row.CashierName,
                row.PaymentType,
                row.PaymentType.ToArabic(),
                row.TotalAmount,
                row.Discount,
                row.ItemCount,
                row.Status,
                row.Status?.ToArabic())).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);

        return dto;
    }
}
