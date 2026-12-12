using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Reports;

namespace Pharmacy.Application.Features.Reports.Queries.GetPurchasesReport;

public sealed class GetPurchasesReportQueryHandler : IQueryHandler<GetPurchasesReportQuery, PurchasesReportDto>
{
    private readonly IReportRepository _reports;
    private readonly IDateTimeProvider _clock;

    public GetPurchasesReportQueryHandler(IReportRepository reports, IDateTimeProvider clock)
    {
        _reports = reports;
        _clock = clock;
    }

    public async Task<Result<PurchasesReportDto>> HandleAsync(
        GetPurchasesReportQuery query,
        CancellationToken cancellationToken)
    {
        var today = _clock.UtcNow.Date;
        var from = (query.From ?? today.AddDays(-29)).Date;
        var to = (query.To ?? today).Date;

        if (to < from)
        {
            return Error.Validation("to", "تاريخ النهاية قبل تاريخ البداية.");
        }

        // The range is inclusive of the end date, so the query runs to the following midnight.
        var exclusiveTo = to.AddDays(1);

        var totals = await _reports.GetPurchaseTotalsAsync(from, exclusiveTo, cancellationToken);
        var byDay = await _reports.GetPurchaseDailyAsync(from, exclusiveTo, cancellationToken);
        var bySupplier = await _reports.GetPurchasesBySupplierAsync(from, exclusiveTo, cancellationToken);
        var lines = await _reports.GetPurchaseItemLinesAsync(from, exclusiveTo, cancellationToken);

        var average = totals.InvoiceCount == 0
            ? 0m
            : Math.Round(totals.TotalCost / totals.InvoiceCount, 2);

        var topItems = lines
            .GroupBy(line => line.ItemNameAr)
            .Select(group => new ReportItemDto(
                group.Key,
                group.Sum(line => line.Quantity),
                Math.Round(group.Sum(line => line.Cost), 2)))
            .OrderByDescending(row => row.Total)
            .ThenBy(row => row.ItemNameAr)
            .Take(10)
            .ToList();

        return new PurchasesReportDto(
            from,
            to,
            new PurchaseTotalsDto(
                totals.InvoiceCount,
                totals.SubTotal,
                totals.DiscountTotal,
                totals.ExpensesTotal,
                totals.TaxTotal,
                totals.TotalCost,
                average,
                totals.BonusQuantity,
                totals.ItemsCount),
            ReportSeries.Fill(from, to, byDay),
            bySupplier
                .Select(row => new PurchaseSupplierDto(
                    row.Name,
                    row.Count,
                    row.Total,
                    totals.TotalCost == 0m ? 0m : Math.Round(row.Total * 100m / totals.TotalCost, 1)))
                .ToList(),
            topItems);
    }
}
