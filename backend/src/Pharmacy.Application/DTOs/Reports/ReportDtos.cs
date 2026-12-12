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
    int ExpiryAlertDays,
    int ExpiredCount,
    decimal ExpiredValue,
    IReadOnlyList<StockCategoryDto> ByCategory);

public sealed record CustomerDebtDto(
    int CustomerId,
    string Code,
    string FullName,
    string? Phone,
    decimal Balance,
    decimal CreditLimit,
    decimal AvailableCredit,
    bool OverLimit,
    DateTime? LastEntryDate);

/// <summary>What the pharmacy is owed (FR-RPT-05): the total, and each patient behind it.</summary>
public sealed record DebtReportDto(
    decimal TotalReceivables,
    int CustomersWithDebt,
    int OverLimitCount,
    decimal OverLimitTotal,
    IReadOnlyList<CustomerDebtDto> Customers);

public sealed record PurchaseTotalsDto(
    int InvoiceCount,
    decimal SubTotal,
    decimal DiscountTotal,
    decimal ExpensesTotal,
    decimal TaxTotal,
    decimal TotalCost,
    decimal AverageInvoice,
    decimal BonusQuantity,
    int ItemsCount);

public sealed record PurchaseSupplierDto(string Name, int Count, decimal Total, decimal Share);

/// <summary>What the pharmacy bought over a period: the money, the days, the suppliers, the items (FR-RPT-03).</summary>
public sealed record PurchasesReportDto(
    DateTime From,
    DateTime To,
    PurchaseTotalsDto Totals,
    IReadOnlyList<ReportDayDto> ByDay,
    IReadOnlyList<PurchaseSupplierDto> BySupplier,
    IReadOnlyList<ReportItemDto> TopItems);
