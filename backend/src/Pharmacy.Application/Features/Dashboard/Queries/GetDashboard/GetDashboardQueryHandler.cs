using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Reports;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;
using Pharmacy.Application.Features.Settings;

namespace Pharmacy.Application.Features.Dashboard.Queries.GetDashboard;

public sealed class GetDashboardQueryHandler : IQueryHandler<GetDashboardQuery, DashboardDto>
{
    private static readonly string[] DayNames = ["الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت"];

    private readonly IDashboardRepository _dashboard;
    private readonly IDateTimeProvider _clock;
    private readonly IReferenceDataRepository _referenceData;

    public GetDashboardQueryHandler(IDashboardRepository dashboard, IDateTimeProvider clock, IReferenceDataRepository referenceData)
    {
        _dashboard = dashboard;
        _clock = clock;
        _referenceData = referenceData;
    }

    public async Task<Result<DashboardDto>> HandleAsync(GetDashboardQuery query, CancellationToken cancellationToken)
    {
        var now = _clock.UtcNow;
        var today = now.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var weekStart = today.AddDays(-6);

        var alertDays = SettingsPolicy.ExpiryDays(
            await _referenceData.GetSettingAsync(SettingsPolicy.ExpiryAlertDays, cancellationToken));
        var counters = await _dashboard.GetCountersAsync(today, monthStart, today.AddDays(alertDays), cancellationToken);
        var openShift = await _dashboard.GetOpenShiftAsync(today, cancellationToken);
        var itemLines = await _dashboard.GetItemSaleLinesAsync(monthStart, cancellationToken);
        var days = await _dashboard.GetDailyTotalsAsync(weekStart, today.AddDays(1), cancellationToken);
        var recent = await _dashboard.GetRecentSalesAsync(5, cancellationToken);

        var byDay = days.ToDictionary(day => day.Date.Date);

        var lastSevenDays = Enumerable.Range(0, 7)
            .Select(offset => weekStart.AddDays(offset))
            .Select(date => byDay.TryGetValue(date, out var day)
                ? new DashboardDayDto(date.ToString("yyyy-MM-dd"), DayNames[(int)date.DayOfWeek], day.Count, day.Total)
                : new DashboardDayDto(date.ToString("yyyy-MM-dd"), DayNames[(int)date.DayOfWeek], 0, 0m))
            .ToList();

        return new DashboardDto(
            today,
            counters.TodaySalesCount,
            counters.TodayTotal,
            counters.MonthSalesCount,
            counters.MonthTotal,
            counters.MonthSalesCount == 0 ? 0m : Math.Round(counters.MonthTotal / counters.MonthSalesCount, 2),
            counters.ItemsCount,
            counters.CustomersCount,
            counters.LowStockCount,
            counters.ExpiringSoonCount,
            alertDays,
            counters.ExpiredCount,
            counters.StockValue,
            openShift is null
                ? null
                : new DashboardOpenShiftDto(openShift.Id, openShift.OpenedByName, openShift.OpenedAt, openShift.OpeningCash, openShift.CashSales),
            ItemRevenue.TopItems(itemLines, 5)
                .Select(item => new DashboardTopItemDto(item.ItemNameAr, item.Quantity, item.Revenue))
                .ToList(),
            lastSevenDays,
            recent.Select(sale => new DashboardRecentSaleDto(
                sale.Id,
                sale.InvoiceNo,
                sale.At,
                sale.CustomerName,
                sale.Total,
                sale.PaymentType.ToArabic())).ToList());
    }
}
