namespace Pharmacy.Domain.Enums;

/// <summary>
/// Packaging / dispensing units (ERD: max_unit, mid_unit, min_unit, UnitUsed, selected_unit).
/// The base unit is the smallest one; stock is always kept in base units.
/// </summary>
public enum ItemUnit
{
    BaseUnit = 1,
    Tube = 2,
    Pack = 3,
    Gram = 4,
    Syringe = 5,
    Bottle = 6,
    Strip = 7,
    Sack = 8,
    Box = 9,
    StockingPiece = 10,
    Tablet = 11,
    Carton = 12,
    Bag = 13,
    Inch = 14,
    Patch = 15,
    Milligram = 16,
    Milliliter = 17,
    Unit = 18,
    Capsule = 19
}

public static class ItemUnitExtensions
{
    public static string ToArabic(this ItemUnit value) => value switch
    {
        ItemUnit.BaseUnit => "أصول",
        ItemUnit.Tube => "أنبوبة",
        ItemUnit.Pack => "باك",
        ItemUnit.Gram => "جرام",
        ItemUnit.Syringe => "حقنة",
        ItemUnit.Bottle => "زجاجة",
        ItemUnit.Strip => "شريط",
        ItemUnit.Sack => "شيكارة",
        ItemUnit.Box => "علبة",
        ItemUnit.StockingPiece => "فردة شراب",
        ItemUnit.Tablet => "قرص",
        ItemUnit.Carton => "كرتونة",
        ItemUnit.Bag => "كيس",
        ItemUnit.Inch => "بوصة",
        ItemUnit.Patch => "لزقة",
        ItemUnit.Milligram => "ملجرام",
        ItemUnit.Milliliter => "ملليلتر",
        ItemUnit.Unit => "وحدة",
        ItemUnit.Capsule => "كبسولة",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<ItemUnit>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
