using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>The counters the dashboard shows, gathered in one place so the screen makes one request.</summary>
public sealed record DashboardCounters(
    int TodaySalesCount,
    decimal TodayTotal,
    int MonthSalesCount,
    decimal MonthTotal,
    int ItemsCount,
    int CustomersCount,
    int LowStockCount,
    int ExpiringSoonCount,
    int ExpiredCount,
    decimal StockValue);

public sealed record DashboardOpenShift(
    int Id,
    string OpenedByName,
    DateTime OpenedAt,
    decimal OpeningCash,
    decimal CashSales);

public sealed record DashboardTopItem(string ItemNameAr, decimal Quantity, decimal Total);

public sealed record DashboardDay(DateTime Date, int Count, decimal Total);

public sealed record DashboardRecentSale(
    int Id,
    string InvoiceNo,
    DateTime At,
    string? CustomerName,
    decimal Total,
    PaymentType PaymentType);

/// <summary>Read-only figures for the dashboard. Everything here is a projection, never an entity graph.</summary>
public interface IDashboardRepository
{
    Task<DashboardCounters> GetCountersAsync(
        DateTime today,
        DateTime monthStart,
        DateTime expiringBy,
        CancellationToken cancellationToken);

    Task<DashboardOpenShift?> GetOpenShiftAsync(DateTime today, CancellationToken cancellationToken);

    Task<IReadOnlyList<DashboardTopItem>> GetTopItemsAsync(
        DateTime from,
        int take,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DashboardDay>> GetDailyTotalsAsync(
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DashboardRecentSale>> GetRecentSalesAsync(int take, CancellationToken cancellationToken);
}
