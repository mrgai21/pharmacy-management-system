namespace Pharmacy.Application.DTOs.Reports;

public sealed record ReportTotalsDto(
    int SalesCount,
    decimal SalesTotal,
    decimal DiscountTotal,
    decimal AverageSale,
    int ReturnsCount,
    decimal ReturnsTotal,
    decimal NetTotal,
    decimal CashTotal,
    decimal CardTotal,
    decimal CreditTotal);

public sealed record ReportDayDto(string Date, string DayLabel, int Count, decimal Total);

public sealed record ReportCashierDto(string Name, int Count, decimal Total);

public sealed record ReportPaymentDto(string Code, string Label, int Count, decimal Total);

public sealed record ReportItemDto(string ItemNameAr, decimal Quantity, decimal Total);

public sealed record SalesReportDto(
    DateTime From,
    DateTime To,
    ReportTotalsDto Totals,
    IReadOnlyList<ReportDayDto> ByDay,
    IReadOnlyList<ReportCashierDto> ByCashier,
    IReadOnlyList<ReportPaymentDto> ByPayment,
    IReadOnlyList<ReportItemDto> TopItems);

public sealed record StockCategoryDto(string Label, decimal Quantity, decimal Value);

public sealed record StockReportDto(
    int ItemsCount,
    int BatchesCount,
    decimal StockValue,
    int LowStockCount,
    int ExpiringSoonCount,
    int ExpiredCount,
    decimal ExpiredValue,
    IReadOnlyList<StockCategoryDto> ByCategory);
