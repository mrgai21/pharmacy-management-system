namespace Pharmacy.Domain.Enums;

/// <summary>Top-level item classification from the ERD (category enum on Items).</summary>
public enum ItemCategory
{
    CosmeticsAndMakeup = 1,
    SkinAndBodyCare = 2,
    HairCare = 3,
    ShavingAndPersonalCare = 4,
    OralAndDentalCare = 5,
    MedicinesSolidForms = 6,
    MedicinesSemiSolidForms = 7,
    MedicinesLiquidForms = 8,
    MedicinesPowdersAndGranules = 9,
    MedicinesInjectables = 10,
    MedicalDevicesAndMeasuringTools = 11,
    MedicalAndSurgicalSupplies = 12,
    BabyAndMaternity = 13,
    FoodSupplementsAndNutrition = 14,
    Herbs = 15,
    SportsAndMobilitySupport = 16,
    Other = 17
}

public static class ItemCategoryExtensions
{
    public static string ToArabic(this ItemCategory value) => value switch
    {
        ItemCategory.CosmeticsAndMakeup => "مستحضرات التجميل والمكياج",
        ItemCategory.SkinAndBodyCare => "العناية بالبشرة والجسم",
        ItemCategory.HairCare => "العناية بالشعر",
        ItemCategory.ShavingAndPersonalCare => "الحلاقة والعناية الشخصية",
        ItemCategory.OralAndDentalCare => "العناية بالفم والأسنان",
        ItemCategory.MedicinesSolidForms => "الأدوية – أشكال صلبة",
        ItemCategory.MedicinesSemiSolidForms => "الأدوية – أشكال شبه صلبة",
        ItemCategory.MedicinesLiquidForms => "الأدوية – أشكال سائلة",
        ItemCategory.MedicinesPowdersAndGranules => "الأدوية – مساحيق وحبيبات",
        ItemCategory.MedicinesInjectables => "الأدوية – الحقن",
        ItemCategory.MedicalDevicesAndMeasuringTools => "الأجهزة الطبية وأدوات القياس",
        ItemCategory.MedicalAndSurgicalSupplies => "المستلزمات الطبية والجراحية",
        ItemCategory.BabyAndMaternity => "الأطفال والأمومة",
        ItemCategory.FoodSupplementsAndNutrition => "الأغذية والمكملات والمنتجات الغذائية",
        ItemCategory.Herbs => "الأعشاب",
        ItemCategory.SportsAndMobilitySupport => "الرياضة والدعم الحركي",
        ItemCategory.Other => "أصناف أخرى",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<ItemCategory>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
