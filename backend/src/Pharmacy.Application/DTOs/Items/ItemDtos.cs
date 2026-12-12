using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Items;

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
