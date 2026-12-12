namespace Pharmacy.Domain.Enums;

/// <summary>
/// The chronic diseases listed on the Community Pharmacy Follow Up Sheet, in the sheet's own order.
/// A patient's record carries the ones that apply to them; the list is fixed, so it lives in code
/// rather than in a lookup table.
/// </summary>
public enum ChronicDisease
{
    Dm = 1,
    Htn = 2,
    Ihd = 3,
    Chf = 4,
    Af = 5,
    Ckd = 6,
    Cld = 7,
    CopdAsthma = 8,
    PostCovid = 9,
    HypoHyperThyroidism = 10,
    OldCvs = 11
}

public static class ChronicDiseaseExtensions
{
    public static string ToArabic(this ChronicDisease value) => value switch
    {
        ChronicDisease.Dm => "السكري (DM)",
        ChronicDisease.Htn => "ارتفاع ضغط الدم (HTN)",
        ChronicDisease.Ihd => "قصور الشريان التاجي (IHD)",
        ChronicDisease.Chf => "هبوط عضلة القلب (CHF)",
        ChronicDisease.Af => "الرجفان الأذيني (AF)",
        ChronicDisease.Ckd => "مرض الكلى المزمن (CKD)",
        ChronicDisease.Cld => "مرض الكبد المزمن (CLD)",
        ChronicDisease.CopdAsthma => "الانسداد الرئوي المزمن / الربو (COPD/Asthma)",
        ChronicDisease.PostCovid => "ما بعد كوفيد (Post COVID)",
        ChronicDisease.HypoHyperThyroidism => "قصور أو فرط نشاط الغدة الدرقية",
        ChronicDisease.OldCvs => "أمراض القلب القديمة (Old CVS)",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<ChronicDisease>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
