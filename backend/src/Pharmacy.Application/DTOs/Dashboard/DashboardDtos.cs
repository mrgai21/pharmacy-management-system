namespace Pharmacy.Application.DTOs.Dashboard;

public sealed record DashboardOpenShiftDto(
    int Id,
    string OpenedByName,
    DateTime OpenedAt,
    decimal OpeningCash,
    decimal CashSales);

public sealed record DashboardTopItemDto(string ItemNameAr, decimal Quantity, decimal Total);

public sealed record DashboardDayDto(string Date, string DayLabel, int Count, decimal Total);

public sealed record DashboardRecentSaleDto(
    int Id,
    string InvoiceNo,
    DateTime At,
    string? CustomerName,
    decimal Total,
    string PaymentTypeLabel);

/// <summary>Everything the dashboard shows, in one response.</summary>
public sealed record DashboardDto(
    DateTime Today,
    int TodaySalesCount,
    decimal TodayTotal,
    int MonthSalesCount,
    decimal MonthTotal,
    decimal MonthAverage,
    int ItemsCount,
    int CustomersCount,
    int LowStockCount,
    int ExpiringSoonCount,
    int ExpiryAlertDays,
    int ExpiredCount,
    decimal StockValue,
    DashboardOpenShiftDto? OpenShift,
    IReadOnlyList<DashboardTopItemDto> TopItems,
    IReadOnlyList<DashboardDayDto> LastSevenDays,
    IReadOnlyList<DashboardRecentSaleDto> RecentSales);
