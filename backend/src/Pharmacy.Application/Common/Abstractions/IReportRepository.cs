using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

public sealed record ReportTotals(
    int SalesCount,
    decimal SalesTotal,
    decimal DiscountTotal,
    int ReturnsCount,
    decimal ReturnsTotal,
    decimal CashTotal,
    decimal CardTotal,
    decimal CreditTotal);

public sealed record ReportDayRow(DateTime Date, int Count, decimal Total);

public sealed record ReportCashierRow(int UserId, string Name, int Count, decimal Total);

public sealed record ReportPaymentRow(PaymentType PaymentType, int Count, decimal Total);

public sealed record ReportItemRow(string ItemNameAr, decimal Quantity, decimal Total);

public sealed record ReportStockRow(string Category, decimal Quantity, decimal Value);

public sealed record StockReport(
    int ItemsCount,
    decimal StockValue,
    int LowStockCount,
    int ExpiringSoonCount,
    int ExpiredCount,
    decimal ExpiredValue,
    int BatchesCount);

/// <summary>Read-only aggregates for the reports screen. Every method is a projection.</summary>
public interface IReportRepository
{
    Task<ReportTotals> GetTotalsAsync(DateTime from, DateTime to, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportDayRow>> GetDailyAsync(DateTime from, DateTime to, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportCashierRow>> GetByCashierAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportPaymentRow>> GetByPaymentAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportItemRow>> GetTopItemsAsync(
        DateTime from,
        DateTime to,
        int take,
        CancellationToken cancellationToken);

    Task<StockReport> GetStockAsync(DateTime today, DateTime expiringBy, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportStockRow>> GetStockByCategoryAsync(CancellationToken cancellationToken);
}
