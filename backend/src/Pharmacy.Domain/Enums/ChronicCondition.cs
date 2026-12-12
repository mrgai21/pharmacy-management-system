namespace Pharmacy.Domain.Enums;

/// <summary>Chronic condition recorded for a patient (ERD: ChronicCondition enum).</summary>
public enum ChronicCondition
{
    Diabetes = 1,
    Hypertension = 2,
    Asthma = 3,
    HeartDisease = 4,
    KidneyDisease = 5,
    LiverDisease = 6,
    ThyroidDisorder = 7,
    Arthritis = 8,
    Other = 9
}

public static class ChronicConditionExtensions
{
    public static string ToArabic(this ChronicCondition value) => value switch
    {
        ChronicCondition.Diabetes => "السكري",
        ChronicCondition.Hypertension => "ارتفاع ضغط الدم",
        ChronicCondition.Asthma => "الربو",
        ChronicCondition.HeartDisease => "أمراض القلب",
        ChronicCondition.KidneyDisease => "أمراض الكلى",
        ChronicCondition.LiverDisease => "أمراض الكبد",
        ChronicCondition.ThyroidDisorder => "اضطراب الغدة الدرقية",
        ChronicCondition.Arthritis => "التهاب المفاصل",
        ChronicCondition.Other => "أخرى",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<ChronicCondition>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
