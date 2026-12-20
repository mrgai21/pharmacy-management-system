namespace Pharmacy.Application.Common.Abstractions;

/// <summary>One bar or row the owner's page shows.</summary>
public sealed record FinancialPoint(string Label, decimal Amount, decimal Quantity = 0m);

/// <summary>One movement in the pharmacy, already worded the way the owner reads it.</summary>
public sealed record FinancialOperation(
    string Kind,
    string KindLabel,
    string Reference,
    DateTime At,
    string Description,
    decimal Amount,
    string? Status);

/// <summary>One medicine on the shelf: how much is there and when the first batch expires.</summary>
public sealed record FinancialStockLine(
    string Code,
    string Name,
    decimal Quantity,
    DateTime? Expiry,
    bool Low);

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
    IReadOnlyList<FinancialPoint> TopSuppliers,
    IReadOnlyList<FinancialOperation> Operations,
    IReadOnlyList<FinancialStockLine> Stock);

/// <summary>Where the financial copy goes: the same online service that carries the reminders.</summary>
public sealed record FinancialShareResult(bool Shared, string? OwnerUrl, string? Message);

public sealed record OwnerAccountResult(bool Saved, string? Message);

public interface IFinancialReportSharer
{
    Task<FinancialShareResult> ShareAsync(FinancialSnapshot snapshot, CancellationToken cancellationToken);

    /// <summary>Creates or changes the owner's own login on the online service, during setup.</summary>
    Task<OwnerAccountResult> SetOwnerAccountAsync(string userName, string password, CancellationToken cancellationToken);
}
