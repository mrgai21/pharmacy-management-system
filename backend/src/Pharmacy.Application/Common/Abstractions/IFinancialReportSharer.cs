namespace Pharmacy.Application.Common.Abstractions;

/// <summary>One bar or row the owner's page shows.</summary>
public sealed record FinancialPoint(string Label, decimal Amount, decimal Quantity = 0m);

/// <summary>
/// The financial copy the pharmacy sends online: the same figures its own reports show, in one flat
/// record so the service that stores it needs no knowledge of the pharmacy's tables.
/// </summary>
public sealed record FinancialSnapshot(
    string? BranchName,
    DateTime GeneratedAtUtc,
    DateTime PeriodFrom,
    DateTime PeriodTo,
    decimal SalesTotal,
    int SalesCount,
    decimal ReturnsTotal,
    decimal NetSalesTotal,
    decimal CashTotal,
    decimal CardTotal,
    decimal CreditTotal,
    decimal DiscountTotal,
    decimal PurchasesTotal,
    int PurchaseCount,
    decimal SupplierOwed,
    int SuppliersOwedCount,
    decimal DrawerExpected,
    decimal DrawerCounted,
    decimal DrawerDifference,
    int ShiftCount,
    IReadOnlyList<FinancialPoint> SalesByDay,
    IReadOnlyList<FinancialPoint> TopItems,
    IReadOnlyList<FinancialPoint> TopSuppliers);

/// <summary>Where the financial copy goes: the same online service that carries the reminders.</summary>
public sealed record FinancialShareResult(bool Shared, string? OwnerUrl, string? Message);

public interface IFinancialReportSharer
{
    Task<FinancialShareResult> ShareAsync(FinancialSnapshot snapshot, CancellationToken cancellationToken);
}
