using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.GetSales;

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
            page.Items.Select(invoice => new SaleSummaryDto(
                invoice.Id,
                invoice.InvoiceNo,
                invoice.InvoiceDate,
                invoice.Customer?.FullName,
                invoice.User?.Employee?.FullName ?? invoice.User?.UserName ?? string.Empty,
                invoice.PaymentType,
                invoice.PaymentType.ToArabic(),
                invoice.TotalAmount,
                invoice.Discount,
                invoice.Items.Count,
                invoice.Status,
                invoice.Status?.ToArabic())).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);

        return dto;
    }
}
