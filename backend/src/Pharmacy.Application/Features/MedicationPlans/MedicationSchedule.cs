namespace Pharmacy.Application.Features.MedicationPlans;

/// <summary>
/// The dose times a plan describes. A plan either says how many doses a day (an anchor time plus a
/// rhythm that repeats daily) or the hours between doses; this is the one place that turns either shape
/// into the moments the bridge will message about.
/// </summary>
public static class MedicationSchedule
{
    /// <summary>A course long enough to be real, short enough not to flood the bridge.</summary>
    public const int MaxReminders = 120;

    public static IReadOnlyList<DateTime> DoseTimes(
        DateTime startDate,
        DateTime endDate,
        TimeSpan firstDoseTime,
        int dosesPerDay,
        decimal? intervalHours)
    {
        var first = startDate.Date + firstDoseTime;
        var last = endDate.Date.AddDays(1);
        var times = new List<DateTime>();

        if (intervalHours is > 0)
        {
            var step = TimeSpan.FromHours((double)intervalHours.Value);

            for (var moment = first; moment < last && times.Count < MaxReminders; moment += step)
            {
                times.Add(moment);
            }

            return times;
        }

        if (dosesPerDay <= 0)
        {
            return times;
        }

        var spacing = TimeSpan.FromHours(24d / dosesPerDay);

        for (var day = startDate.Date; day < last && times.Count < MaxReminders; day = day.AddDays(1))
        {
            for (var dose = 0; dose < dosesPerDay && times.Count < MaxReminders; dose++)
            {
                var moment = day + firstDoseTime + (spacing * dose);

                // A dose that spills past the last day of the course is not part of it.
                if (moment >= last)
                {
                    break;
                }

                times.Add(moment);
            }
        }

        return times;
    }
}
