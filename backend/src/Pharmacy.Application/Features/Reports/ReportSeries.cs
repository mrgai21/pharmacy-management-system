using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.DTOs.Reports;

namespace Pharmacy.Application.Features.Reports;

/// <summary>
/// A day-by-day report is read as a calendar, so the days nothing happened still get a row with zero.
/// </summary>
public static class ReportSeries
{
    private static readonly string[] DayNames = ["الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت"];

    public static IReadOnlyList<ReportDayDto> Fill(
        DateTime from,
        DateTime to,
        IReadOnlyList<ReportDayRow> rows)
    {
        var byDate = rows
            .GroupBy(row => row.Date.Date)
            .ToDictionary(
                group => group.Key,
                group => new ReportDayRow(
                    group.Key,
                    group.Sum(row => row.Count),
                    group.Sum(row => row.Total)));

        return Enumerable.Range(0, (to.Date - from.Date).Days + 1)
            .Select(offset => from.Date.AddDays(offset))
            .Select(date => byDate.TryGetValue(date, out var row)
                ? new ReportDayDto(date.ToString("yyyy-MM-dd"), DayNames[(int)date.DayOfWeek], row.Count, row.Total)
                : new ReportDayDto(date.ToString("yyyy-MM-dd"), DayNames[(int)date.DayOfWeek], 0, 0m))
            .ToList();
    }
}
