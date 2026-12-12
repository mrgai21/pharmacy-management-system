using Pharmacy.Application.DTOs.Items;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

/// <summary>Entity to DTO projection for items. One place, so the shape of an item response is defined once.</summary>
public static class ItemMappings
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
            .Select(link => new ActiveIngredientDto(link.ActiveIngredientId, link.ActiveIngredient.Name))
            .OrderBy(ingredient => ingredient.Name)
            .ToList(),
        totalQuantity);
}
