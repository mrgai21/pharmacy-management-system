using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Customers.Queries.SearchCustomers;

/// <summary>Finds a patient by name, code or phone.</summary>
public sealed record SearchCustomersQuery(string? Search, int Page, int PageSize)
    : IQuery<PagedResult<CustomerSummaryDto>>;
