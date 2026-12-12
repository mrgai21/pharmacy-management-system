using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.GetSalesSummary;

/// <summary>The three cards above the sales table: how many sales, their total, and the average.</summary>
public sealed record SalesSummaryDto(int SalesCount, decimal TotalAmount, decimal AverageSale);

public sealed record GetSalesSummaryQuery(
    DateTime? From,
    DateTime? To,
    PaymentType? PaymentType,
    string? Search) : IQuery<SalesSummaryDto>;
