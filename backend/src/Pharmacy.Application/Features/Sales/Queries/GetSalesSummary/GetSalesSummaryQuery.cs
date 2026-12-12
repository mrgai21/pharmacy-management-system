using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.Queries.GetSalesSummary;

/// <summary>Asks for the totals behind the sales screen's summary cards.</summary>
public sealed record GetSalesSummaryQuery(
    DateTime? From,
    DateTime? To,
    PaymentType? PaymentType,
    string? Search) : IQuery<SalesSummaryDto>;
