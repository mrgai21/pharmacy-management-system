using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Application.Mappings;

namespace Pharmacy.Application.Features.Customers.Queries.SearchCustomers;

public sealed class SearchCustomersQueryHandler
    : IQueryHandler<SearchCustomersQuery, PagedResult<CustomerSummaryDto>>
{
    private readonly ICustomerRepository _customers;
    private readonly ICustomerCreditRepository _credit;

    public SearchCustomersQueryHandler(ICustomerRepository customers, ICustomerCreditRepository credit)
    {
        _customers = customers;
        _credit = credit;
    }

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

        // One read for the whole page: the list shows what each patient owes beside their name.
        var balances = await _credit.GetBalancesAsync(
            page.Items.Select(customer => customer.Id).ToList(),
            cancellationToken);

        return new PagedResult<CustomerSummaryDto>(
            page.Items
                .Select(customer => customer.ToSummary(balances.GetValueOrDefault(customer.Id)))
                .ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
