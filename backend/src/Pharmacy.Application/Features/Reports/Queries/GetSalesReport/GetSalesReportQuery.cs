using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Reports.Queries.GetSalesReport;

/// <summary>Sales between two dates, broken down by day, cashier, payment method and item.</summary>
public sealed record GetSalesReportQuery(DateTime? From, DateTime? To) : IQuery<SalesReportDto>;
