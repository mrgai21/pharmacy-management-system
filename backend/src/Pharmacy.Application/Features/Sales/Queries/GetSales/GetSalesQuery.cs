using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.Queries.GetSales;

/// <summary>
/// Sales history. The filters mirror the mockups: a date range, the payment type, and a free search
/// over the invoice number or the customer's name.
/// </summary>
public sealed record GetSalesQuery(
    DateTime? From,
    DateTime? To,
    PaymentType? PaymentType,
    string? Search,
    int Page,
    int PageSize) : IQuery<PagedResult<SaleSummaryDto>>;
