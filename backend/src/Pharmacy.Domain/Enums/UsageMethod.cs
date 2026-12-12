namespace Pharmacy.Domain.Enums;

/// <summary>How the medicine is used (ERD: usageMethod enum on Items).</summary>
public enum UsageMethod
{
    NasalInhalation = 1,
    OralInhalation = 2,
    Oral = 3,
    Subcutaneous = 4,
    Rectal = 5,
    Topical = 6,
    Otic = 7,
    Nasal = 8,
    Ophthalmic = 9,
    OphthalmicOticNasal = 10,
    Vaginal = 11,
    Intravenous = 12,
    Intramuscular = 13,
    IntramuscularIntravenous = 14,
    Other = 15
}

public static class UsageMethodExtensions
{
    public static string ToArabic(this UsageMethod value) => value switch
    {
        UsageMethod.NasalInhalation => "استنشاق انفي",
        UsageMethod.OralInhalation => "استنشاق فمي",
        UsageMethod.Oral => "عن طريق الفم",
        UsageMethod.Subcutaneous => "تحت الجلد",
        UsageMethod.Rectal => "شرجي",
        UsageMethod.Topical => "الجلد",
        UsageMethod.Otic => "الأذن",
        UsageMethod.Nasal => "الأنف",
        UsageMethod.Ophthalmic => "العين",
        UsageMethod.OphthalmicOticNasal => "عين / أذن / أنف",
        UsageMethod.Vaginal => "المهبل",
        UsageMethod.Intravenous => "الوريد",
        UsageMethod.Intramuscular => "العضل",
        UsageMethod.IntramuscularIntravenous => "العضل / الوريد",
        UsageMethod.Other => "اخرى",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<UsageMethod>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
