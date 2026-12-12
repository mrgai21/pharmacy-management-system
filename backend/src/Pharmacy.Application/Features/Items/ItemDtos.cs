using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Items;

/// <summary>One row of the items list.</summary>
public sealed record ItemSummaryDto(
    int Id,
    string Code,
    string NameAr,
    string? NameEn,
    string? Barcode,
    ItemCategory Category,
    string CategoryLabel,
    ItemSubCategory SubCategory,
    string SubCategoryLabel,
    ItemUnit MinUnit,
    string MinUnitLabel,
    bool IsSellingSuspended,
    bool IsPurchasingSuspended,
    bool RequiresPrescription,
    int MinStockLevel,
    bool IsBelowMinStock,
    decimal TotalQuantity);

/// <summary>Everything the item form shows for one item.</summary>
public sealed record ItemDetailDto(
    int Id,
    string Code,
    string NameAr,
    string? NameEn,
    string? Barcode,
    ItemCategory Category,
    string CategoryLabel,
    ItemSubCategory SubCategory,
    string SubCategoryLabel,
    UsageMethod UsageMethod,
    string UsageMethodLabel,
    ItemOrigin Origin,
    string OriginLabel,
    ItemUnit MaxUnit,
    string MaxUnitLabel,
    ItemUnit MidUnit,
    string MidUnitLabel,
    ItemUnit MinUnit,
    string MinUnitLabel,
    int MaxToMidAmount,
    int MidToMinAmount,
    bool IsSellingSuspended,
    bool IsPurchasingSuspended,
    bool RequiresPrescription,
    int MinStockLevel,
    int? CompanyId,
    string? CompanyName,
    IReadOnlyList<ActiveIngredientDto> ActiveIngredients,
    decimal TotalQuantity);

public sealed record ActiveIngredientDto(int Id, string Name);

internal static class ItemMappings
{
    public static ItemSummaryDto ToSummary(this Item item, decimal totalQuantity) => new(
        item.Id,
        item.Code,
        item.NameAr,
        item.NameEn,
        item.Barcode,
        item.Category,
        item.Category.ToArabic(),
        item.SubCategory,
        item.SubCategory.ToArabic(),
        item.MinUnit,
        item.MinUnit.ToArabic(),
        item.IsSellingSuspended,
        item.IsPurchasingSuspended,
        item.RequiresPrescription,
        item.MinStockLevel,
        totalQuantity <= item.MinStockLevel,
        totalQuantity);

    public static ItemDetailDto ToDetail(this Item item, decimal totalQuantity) => new(
        item.Id,
        item.Code,
        item.NameAr,
        item.NameEn,
        item.Barcode,
        item.Category,
        item.Category.ToArabic(),
        item.SubCategory,
        item.SubCategory.ToArabic(),
        item.UsageMethod,
        item.UsageMethod.ToArabic(),
        item.Origin,
        item.Origin.ToArabic(),
        item.MaxUnit,
        item.MaxUnit.ToArabic(),
        item.MidUnit,
        item.MidUnit.ToArabic(),
        item.MinUnit,
        item.MinUnit.ToArabic(),
        item.MaxToMidAmount,
        item.MidToMinAmount,
        item.IsSellingSuspended,
        item.IsPurchasingSuspended,
        item.RequiresPrescription,
        item.MinStockLevel,
        item.CompanyId,
        item.Company?.Name,
        item.ActiveIngredients
            .Select(x => new ActiveIngredientDto(x.ActiveIngredientId, x.ActiveIngredient.Name))
            .OrderBy(x => x.Name)
            .ToList(),
        totalQuantity);
}
