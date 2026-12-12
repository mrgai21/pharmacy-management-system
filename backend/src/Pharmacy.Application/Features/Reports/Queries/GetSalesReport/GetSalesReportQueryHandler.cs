using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Reports;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Reports.Queries.GetSalesReport;

public sealed class GetSalesReportQueryHandler : IQueryHandler<GetSalesReportQuery, SalesReportDto>
{
    private static readonly string[] DayNames = ["الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت"];

    private readonly IReportRepository _reports;
    private readonly IDateTimeProvider _clock;

    public GetSalesReportQueryHandler(IReportRepository reports, IDateTimeProvider clock)
    {
        _reports = reports;
        _clock = clock;
    }

    public async Task<Result<SalesReportDto>> HandleAsync(
        GetSalesReportQuery query,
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

        var totals = await _reports.GetTotalsAsync(from, exclusiveTo, cancellationToken);
        var byDay = await _reports.GetDailyAsync(from, exclusiveTo, cancellationToken);
        var byCashier = await _reports.GetByCashierAsync(from, exclusiveTo, cancellationToken);
        var byPayment = await _reports.GetByPaymentAsync(from, exclusiveTo, cancellationToken);
        var itemLines = await _reports.GetItemSaleLinesAsync(from, exclusiveTo, cancellationToken);

        var days = byDay.ToDictionary(row => row.Date.Date);

        var series = Enumerable.Range(0, (to - from).Days + 1)
            .Select(offset => from.AddDays(offset))
            .Select(date => days.TryGetValue(date, out var row)
                ? new ReportDayDto(date.ToString("yyyy-MM-dd"), DayNames[(int)date.DayOfWeek], row.Count, row.Total)
                : new ReportDayDto(date.ToString("yyyy-MM-dd"), DayNames[(int)date.DayOfWeek], 0, 0m))
            .ToList();

        return new SalesReportDto(
            from,
            to,
            new ReportTotalsDto(
                totals.SalesCount,
                totals.SalesTotal,
                totals.DiscountTotal,
                totals.SalesCount == 0 ? 0m : Math.Round(totals.SalesTotal / totals.SalesCount, 2),
                totals.ReturnsCount,
                totals.ReturnsTotal,
                Math.Round(totals.SalesTotal - totals.ReturnsTotal, 2),
                totals.CashTotal,
                totals.CardTotal,
                totals.CreditTotal),
            series,
            byCashier.Select(row => new ReportCashierDto(row.Name, row.Count, row.Total)).ToList(),
            byPayment.Select(row => new ReportPaymentDto(row.PaymentType.ToString(), row.PaymentType.ToArabic(), row.Count, row.Total)).ToList(),
            ItemRevenue.TopItems(itemLines, 10)
                .Select(row => new ReportItemDto(row.ItemNameAr, row.Quantity, row.Revenue))
                .ToList());
    }
}
