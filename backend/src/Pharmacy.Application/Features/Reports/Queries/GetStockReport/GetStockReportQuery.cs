using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Reports.Queries.GetStockReport;

/// <summary>Where the money in the stock room is: value, low stock, expiry, and value by category.</summary>
public sealed record GetStockReportQuery : IQuery<StockReportDto>;
