namespace Pharmacy.Domain.Enums;

/// <summary>Where the item was produced or sourced (ERD: origin enum on Items).</summary>
public enum ItemOrigin
{
    Local = 1,
    Imported = 2,
    LocallyManufactured = 3,
    PrivateImport = 4,
    Investment = 5,
    Other = 6
}

public static class ItemOriginExtensions
{
    public static string ToArabic(this ItemOrigin value) => value switch
    {
        ItemOrigin.Local => "محلي",
        ItemOrigin.Imported => "مستورد",
        ItemOrigin.LocallyManufactured => "مصنع محلي",
        ItemOrigin.PrivateImport => "مستورد خاص",
        ItemOrigin.Investment => "استثماري",
        ItemOrigin.Other => "أخرى",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<ItemOrigin>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
