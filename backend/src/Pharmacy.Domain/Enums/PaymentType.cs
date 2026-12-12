namespace Pharmacy.Domain.Enums;

/// <summary>How a sales invoice is paid (ERD: PaymentType enum). Credit is the "آجل" account sale.</summary>
public enum PaymentType
{
    Cash = 1,
    Visa = 2,
    HomeDelivery = 3,
    Credit = 4
}

public static class PaymentTypeExtensions
{
    public static string ToArabic(this PaymentType value) => value switch
    {
        PaymentType.Cash => "كاش",
        PaymentType.Visa => "فيزا",
        PaymentType.HomeDelivery => "توصيل منازل",
        PaymentType.Credit => "آجل",
        _ => value.ToString()
    };

    public static IReadOnlyList<EnumOption> Options() =>
        Enum.GetValues<PaymentType>().Select(v => new EnumOption(v.ToString(), v.ToArabic())).ToList();
}
