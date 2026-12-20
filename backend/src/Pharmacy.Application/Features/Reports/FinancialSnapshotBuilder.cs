using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Reports;

/// <summary>
/// Turns what the reports already computed into the copy that goes online. The arithmetic here is
/// deliberately small: it adds up the drawer, and takes the net sales figure rather than recomputing it.
/// </summary>
public static class FinancialSnapshotBuilder
{
    public static FinancialSnapshot Build(
        string? branchName,
        DateTime generatedAtUtc,
        DateTime from,
        DateTime to,
        SalesFigures sales,
        PurchaseFigures purchases,
        DrawerFigures drawer,
        IReadOnlyList<FinancialPoint> salesByDay,
        IReadOnlyList<FinancialPoint> topItems,
        IReadOnlyList<FinancialPoint> topSuppliers,
        IReadOnlyList<FinancialOperation> operations,
        IReadOnlyList<FinancialStockLine> stock) =>
        new(
            branchName,
            generatedAtUtc,
            from,
            to,
            sales.Total,
            sales.Count,
            sales.Returns,
            Math.Round(sales.Total - sales.Returns, 2),
            sales.Cash,
            sales.Card,
            sales.Credit,
            sales.Discount,
            purchases.Total,
            purchases.Count,
            purchases.SupplierOwed,
            purchases.SuppliersOwedCount,
            drawer.Expected,
            drawer.Counted,
            Math.Round(drawer.Counted - drawer.Expected, 2),
            drawer.ShiftCount,
            salesByDay,
            topItems,
            topSuppliers,
            operations,
            stock);

    public sealed record SalesFigures(
        int Count,
        decimal Total,
        decimal Returns,
        decimal Cash,
        decimal Card,
        decimal Credit,
        decimal Discount);

    public sealed record PurchaseFigures(
        decimal Total,
        int Count,
        decimal SupplierOwed,
        int SuppliersOwedCount);

    public sealed record DrawerFigures(decimal Expected, decimal Counted, int ShiftCount);

    /// <summary>The word the owner reads for each kind of movement.</summary>
    public static string OperationLabel(string kind) => kind switch
    {
        "sale" => "بيع",
        "purchase" => "شراء",
        "return" => "مرتجع",
        "shift" => "وردية",
        _ => kind
    };

    /// <summary>A line is low when the shelf is at or under the item's own minimum.</summary>
    public static bool IsLow(decimal quantity, decimal minStockLevel) => quantity <= minStockLevel;

    /// <summary>
    /// The drawer over a period: what the closed shifts should have held and what was counted, plus the
    /// shift that is still open, so the owner sees the drawer as it stands right now.
    /// </summary>
    public static DrawerFigures Drawer(IReadOnlyList<Shift> closed, Shift? open)
    {
        var expected = closed.Sum(shift => shift.ExpectedCash ?? 0m);
        var counted = closed.Sum(shift => shift.CountedCash ?? 0m);
        var count = closed.Count;

        if (open is not null)
        {
            // An open shift has not been counted yet: what it should hold is the figure the owner can use.
            var openExpected = open.ExpectedCash ?? open.OpeningCash;
            expected += openExpected;
            counted += openExpected;
            count++;
        }

        return new DrawerFigures(Math.Round(expected, 2), Math.Round(counted, 2), count);
    }
}
