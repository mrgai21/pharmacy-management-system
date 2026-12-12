using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;

namespace Pharmacy.Application.Features.Purchases.Queries.GetPurchases;

/// <summary>Paged purchase invoices. Search matches the supplier name or the supplier's invoice number.</summary>
public sealed record GetPurchasesQuery(string? Search, int Page, int PageSize, int? SupplierId = null)
    : IQuery<PagedResult<PurchaseSummaryDto>>;
