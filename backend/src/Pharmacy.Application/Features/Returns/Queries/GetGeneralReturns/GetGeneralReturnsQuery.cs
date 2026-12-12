using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Returns.Queries.GetGeneralReturns;

/// <summary>Paged returns taken without an invoice.</summary>
public sealed record GetGeneralReturnsQuery(string? Search, int Page, int PageSize)
    : IQuery<PagedResult<GeneralReturnSummaryDto>>;
