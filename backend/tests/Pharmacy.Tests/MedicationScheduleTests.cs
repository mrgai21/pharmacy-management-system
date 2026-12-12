using Pharmacy.Application.Features.MedicationPlans;

namespace Pharmacy.Tests;

/// <summary>
/// The dose times a plan produces are what the patient is messaged about, so the rhythm has to be
/// exactly what the pharmacist wrote: three doses a day is three, not two and a leftover.
/// </summary>
public sealed class MedicationScheduleTests
{
    private static readonly DateTime Start = new(2026, 12, 12);
    private static readonly DateTime End = new(2026, 12, 14);

    [Fact]
    public void Three_doses_a_day_gives_three_times_each_day()
    {
        var times = MedicationSchedule.DoseTimes(Start, End, new TimeSpan(8, 0, 0), 3, null);

        // 08:00, 16:00 and midnight, and the midnight of the last day is already past the course.
        Assert.Equal(8, times.Count);
        Assert.Equal(new DateTime(2026, 12, 12, 8, 0, 0), times[0]);
        Assert.Equal(new DateTime(2026, 12, 12, 16, 0, 0), times[1]);
        Assert.Equal(new DateTime(2026, 12, 13, 0, 0, 0), times[2]);
        Assert.Equal(new DateTime(2026, 12, 14, 16, 0, 0), times[^1]);
    }

    [Fact]
    public void One_dose_a_day_lands_at_the_anchor_time_every_day()
    {
        var times = MedicationSchedule.DoseTimes(Start, End, new TimeSpan(21, 30, 0), 1, null);

        Assert.Equal(3, times.Count);
        Assert.All(times, time => Assert.Equal(new TimeSpan(21, 30, 0), time.TimeOfDay));
    }

    [Fact]
    public void An_interval_schedule_walks_forward_in_hours()
    {
        var times = MedicationSchedule.DoseTimes(Start, Start, new TimeSpan(6, 0, 0), 0, 8m);

        Assert.Equal(3, times.Count);
        Assert.Equal(new DateTime(2026, 12, 12, 6, 0, 0), times[0]);
        Assert.Equal(new DateTime(2026, 12, 12, 22, 0, 0), times[^1]);
    }

    [Fact]
    public void A_plan_with_no_rhythm_produces_nothing()
    {
        Assert.Empty(MedicationSchedule.DoseTimes(Start, End, new TimeSpan(8, 0, 0), 0, null));
    }

    [Fact]
    public void A_long_course_is_capped_so_one_plan_cannot_flood_the_bridge()
    {
        var times = MedicationSchedule.DoseTimes(Start, Start.AddDays(365), new TimeSpan(8, 0, 0), 4, null);

        Assert.Equal(MedicationSchedule.MaxReminders, times.Count);
    }
}
