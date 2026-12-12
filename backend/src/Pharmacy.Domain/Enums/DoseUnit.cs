namespace Pharmacy.Domain.Enums;

/// <summary>Unit in which a single dose is measured (ERD: DoseUnit enum on MedicationPlan).</summary>
public enum DoseUnit
{
    Tablet = 1,
    Capsule = 2,
    Milliliter = 3,
    Drop = 4,
    Puff = 5,
    Sachet = 6,
    Gram = 7,
    Unit = 8,
    Injection = 9
}

public static class DoseUnitExtensions
{
    public static string ToArabic(this DoseUnit value) => value switch
    {
        DoseUnit.Tablet => "قرص",
        DoseUnit.Capsule => "كبسولة",
        DoseUnit.Milliliter => "ملليلتر",
        DoseUnit.Drop => "نقطة",
        DoseUnit.Puff => "بخة",
        DoseUnit.Sachet => "كيس",
        DoseUnit.Gram => "جرام",
        DoseUnit.Unit => "وحدة",
        DoseUnit.Injection => "حقنة",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<DoseUnit>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
