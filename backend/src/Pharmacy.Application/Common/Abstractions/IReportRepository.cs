using Pharmacy.Application.Features.Reports;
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

public sealed record ReportStockRow(string Category, decimal Quantity, decimal Value);

public sealed record PurchaseReportTotals(
    int InvoiceCount,
    decimal SubTotal,
    decimal DiscountTotal,
    decimal ExpensesTotal,
    decimal TaxTotal,
    decimal TotalCost,
    decimal BonusQuantity,
    int ItemsCount);

public sealed record ReportSupplierRow(string Name, int Count, decimal Total);

public sealed record ItemPurchaseLine(string ItemNameAr, decimal Quantity, decimal Cost);

/// <summary>One thing that happened in the pharmacy, as the owner reads it: what, when, how much.</summary>
public sealed record ReportOperationRow(
    string Kind,
    string Reference,
    DateTime At,
    string Description,
    decimal Amount,
    string? Status);

/// <summary>One medicine on the shelf, with the batch that expires first.</summary>
public sealed record ReportStockLineRow(
    string Code,
    string ItemNameAr,
    decimal Quantity,
    DateTime? NearestExpiry,
    decimal MinStockLevel);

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

    Task<IReadOnlyList<ItemSaleLine>> GetItemSaleLinesAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<StockReport> GetStockAsync(DateTime today, DateTime expiringBy, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportStockRow>> GetStockByCategoryAsync(CancellationToken cancellationToken);

    Task<PurchaseReportTotals> GetPurchaseTotalsAsync(DateTime from, DateTime to, CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportDayRow>> GetPurchaseDailyAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportSupplierRow>> GetPurchasesBySupplierAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportOperationRow>> GetOperationsAsync(
        DateTime from,
        DateTime to,
        int take,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ReportStockLineRow>> GetStockLinesAsync(int take, CancellationToken cancellationToken);

    Task<IReadOnlyList<ItemPurchaseLine>> GetPurchaseItemLinesAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);
}
