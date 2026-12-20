using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Reports.Commands.ShareFinancialReport;

public sealed class ShareFinancialReportCommandHandler
    : ICommandHandler<ShareFinancialReportCommand, FinancialShareDto>
{
    private const int DefaultDays = 30;

    private readonly IReportRepository _reports;
    private readonly ISupplierRepository _suppliers;
    private readonly IShiftRepository _shifts;
    private readonly IFinancialReportSharer _sharer;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;

    public ShareFinancialReportCommandHandler(
        IReportRepository reports,
        ISupplierRepository suppliers,
        IShiftRepository shifts,
        IFinancialReportSharer sharer,
        ICurrentUser currentUser,
        IDateTimeProvider clock)
    {
        _reports = reports;
        _suppliers = suppliers;
        _shifts = shifts;
        _sharer = sharer;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Result<FinancialShareDto>> HandleAsync(
        ShareFinancialReportCommand command,
        CancellationToken cancellationToken)
    {
        var days = Math.Clamp(command.Days ?? DefaultDays, 1, 365);
        var now = _clock.UtcNow;
        var to = now.Date;
        var from = to.AddDays(-(days - 1));
        var exclusiveTo = to.AddDays(1);

        var totals = await _reports.GetTotalsAsync(from, exclusiveTo, cancellationToken);
        var byDay = await _reports.GetDailyAsync(from, exclusiveTo, cancellationToken);
        var itemLines = await _reports.GetItemSaleLinesAsync(from, exclusiveTo, cancellationToken);

        var purchaseTotals = await _reports.GetPurchaseTotalsAsync(from, exclusiveTo, cancellationToken);
        var purchasesBySupplier = await _reports.GetPurchasesBySupplierAsync(from, exclusiveTo, cancellationToken);

        var balances = await _suppliers.GetBalancesAsync(cancellationToken);
        var owed = balances.Where(row => row.PurchasesTotal - row.PaymentsTotal > 0m).ToList();

        var operations = await _reports.GetOperationsAsync(from, exclusiveTo, 60, cancellationToken);
        var stockLines = await _reports.GetStockLinesAsync(200, cancellationToken);

        var closedShifts = await _shifts.GetClosedAsync(from, exclusiveTo, cancellationToken);
        var openShift = _currentUser.UserId is int userId
            ? await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken)
            : null;

        var sales = new FinancialSnapshotBuilder.SalesFigures(
            totals.SalesCount,
            totals.SalesTotal,
            totals.ReturnsTotal,
            totals.CashTotal,
            totals.CardTotal,
            totals.CreditTotal,
            totals.DiscountTotal);

        var purchases = new FinancialSnapshotBuilder.PurchaseFigures(
            purchaseTotals.TotalCost,
            purchaseTotals.InvoiceCount,
            Math.Round(owed.Sum(row => row.PurchasesTotal - row.PaymentsTotal), 2),
            owed.Count);

        var snapshot = FinancialSnapshotBuilder.Build(
            null,
            now,
            from,
            to,
            sales,
            purchases,
            FinancialSnapshotBuilder.Drawer(closedShifts, openShift),
            ReportSeries.Fill(from, to, byDay)
                .Select(day => new FinancialPoint(day.Date[5..], day.Total))
                .ToList(),
            ItemRevenue.TopItems(itemLines, 10)
                .Select(row => new FinancialPoint(row.ItemNameAr, row.Revenue, row.Quantity))
                .ToList(),
            purchasesBySupplier
                .Take(10)
                .Select(row => new FinancialPoint(row.Name, row.Total))
                .ToList(),
            operations
                .Select(row => new FinancialOperation(
                    row.Kind,
                    FinancialSnapshotBuilder.OperationLabel(row.Kind),
                    row.Reference,
                    row.At,
                    row.Description,
                    row.Amount,
                    row.Status))
                .ToList(),
            stockLines
                .Select(row => new FinancialStockLine(
                    row.Code,
                    row.ItemNameAr,
                    row.Quantity,
                    row.NearestExpiry,
                    FinancialSnapshotBuilder.IsLow(row.Quantity, row.MinStockLevel)))
                .ToList());

        var result = await _sharer.ShareAsync(snapshot, cancellationToken);

        return result.Shared
            ? new FinancialShareDto(true, result.OwnerUrl, result.Message, now)
            : Error.Validation("bridge", result.Message ?? "تعذر رفع التقارير على الخدمة الأونلاين.");
    }
}
