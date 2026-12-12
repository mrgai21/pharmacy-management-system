using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Returns.Queries.GetSalesReturns;

/// <summary>Paged sales returns. Search matches the original invoice number or the patient name.</summary>
public sealed record GetSalesReturnsQuery(string? Search, int Page, int PageSize)
    : IQuery<PagedResult<SalesReturnSummaryDto>>;
