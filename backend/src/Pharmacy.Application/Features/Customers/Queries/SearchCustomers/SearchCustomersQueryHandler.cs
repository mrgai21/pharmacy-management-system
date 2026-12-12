using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Customers.Queries.SearchCustomers;

public sealed class SearchCustomersQueryHandler
    : IQueryHandler<SearchCustomersQuery, PagedResult<CustomerSummaryDto>>
{
    private readonly ICustomerRepository _customers;

    public SearchCustomersQueryHandler(ICustomerRepository customers) => _customers = customers;

    public async Task<Result<PagedResult<CustomerSummaryDto>>> HandleAsync(
        SearchCustomersQuery query,
        CancellationToken cancellationToken)
    {
        var paging = new PageRequest(query.Page, query.PageSize);

        var page = await _customers.SearchAsync(
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            paging.NormalizedPage,
            paging.NormalizedPageSize,
            cancellationToken);

        return new PagedResult<CustomerSummaryDto>(
            page.Items.Select(customer => customer.ToSummary()).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
