using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Features.Reports;

namespace Pharmacy.Tests;

/// <summary>
/// A day-by-day report is read as a calendar: every day in the range gets a row, and a day with no
/// invoices shows zero instead of disappearing.
/// </summary>
public sealed class ReportSeriesTests
{
    [Fact]
    public void Days_without_movement_still_get_a_zero_row()
    {
        var from = new DateTime(2026, 12, 1);
        var to = new DateTime(2026, 12, 4);

        var series = ReportSeries.Fill(
            from,
            to,
            [new ReportDayRow(new DateTime(2026, 12, 2), 3, 250m)]);

        Assert.Equal(4, series.Count);
        Assert.Equal("2026-12-01", series[0].Date);
        Assert.Equal(0, series[0].Count);
        Assert.Equal(0m, series[0].Total);
        Assert.Equal(3, series[1].Count);
        Assert.Equal(250m, series[1].Total);
        Assert.Equal("2026-12-04", series[3].Date);
    }

    [Fact]
    public void The_day_label_is_the_arabic_weekday()
    {
        // 2026-12-01 is a Tuesday.
        var series = ReportSeries.Fill(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1), []);

        Assert.Single(series);
        Assert.Equal("الثلاثاء", series[0].DayLabel);
    }

    [Fact]
    public void Rows_stamped_with_a_time_land_on_their_day()
    {
        var series = ReportSeries.Fill(
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 2),
            [new ReportDayRow(new DateTime(2026, 12, 2, 15, 30, 0), 1, 90m)]);

        Assert.Equal(0m, series[0].Total);
        Assert.Equal(90m, series[1].Total);
    }

    [Fact]
    public void Two_rows_for_the_same_day_add_up()
    {
        var series = ReportSeries.Fill(
            new DateTime(2026, 12, 1),
            new DateTime(2026, 12, 1),
            [
                new ReportDayRow(new DateTime(2026, 12, 1), 1, 40m),
                new ReportDayRow(new DateTime(2026, 12, 1), 2, 60m)
            ]);

        Assert.Single(series);
        Assert.Equal(3, series[0].Count);
        Assert.Equal(100m, series[0].Total);
    }
}
