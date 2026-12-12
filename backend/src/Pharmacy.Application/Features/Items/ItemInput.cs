using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Items;

/// <summary>The editable fields of an item, shared by create and update.</summary>
public sealed record ItemInput(
    string NameAr,
    string? NameEn,
    string? Barcode,
    ItemCategory Category,
    ItemSubCategory SubCategory,
    UsageMethod UsageMethod,
    ItemOrigin Origin,
    ItemUnit MaxUnit,
    ItemUnit MidUnit,
    ItemUnit MinUnit,
    int MaxToMidAmount,
    int MidToMinAmount,
    bool IsSellingSuspended,
    bool IsPurchasingSuspended,
    bool RequiresPrescription,
    int MinStockLevel,
    int? CompanyId,
    IReadOnlyCollection<int> ActiveIngredientIds);

internal static class ItemInputValidator
{
    /// <summary>
    /// Checks everything the database would otherwise reject with a 500: required fields, the
    /// packaging ratios, duplicate barcode, and lookups that must exist.
    /// </summary>
    public static async Task<Dictionary<string, string[]>> ValidateAsync(
        ItemInput input,
        int? itemIdBeingUpdated,
        IItemRepository items,
        IReferenceDataRepository referenceData,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(input.NameAr))
        {
            errors["nameAr"] = ["الاسم العربي للصنف مطلوب."];
        }
        else if (input.NameAr.Trim().Length > 250)
        {
            errors["nameAr"] = ["الاسم العربي أطول من 250 حرف."];
        }

        if (input.NameEn is { Length: > 250 })
        {
            errors["nameEn"] = ["الاسم الإنجليزي أطول من 250 حرف."];
        }

        if (!Enum.IsDefined(input.Category))
        {
            errors["category"] = ["التصنيف غير معروف."];
        }

        if (!Enum.IsDefined(input.SubCategory))
        {
            errors["subCategory"] = ["التصنيف الفرعي غير معروف."];
        }

        if (input.MinStockLevel < 0)
        {
            errors["minStockLevel"] = ["حد التنبيه للمخزون لا يمكن أن يكون سالباً."];
        }

        if (input.MaxToMidAmount < 1)
        {
            errors["maxToMidAmount"] = ["عدد الوحدات المتوسطة داخل الوحدة الكبرى يجب أن يكون 1 على الأقل."];
        }

        if (input.MidToMinAmount < 1)
        {
            errors["midToMinAmount"] = ["عدد الوحدات الصغرى داخل الوحدة المتوسطة يجب أن يكون 1 على الأقل."];
        }

        if (input.MaxToMidAmount > 100000 || input.MidToMinAmount > 100000)
        {
            errors["maxToMidAmount"] = ["معامل التحويل كبير بشكل غير منطقي."];
        }

        var barcode = input.Barcode?.Trim();
        if (!string.IsNullOrEmpty(barcode))
        {
            if (barcode.Length > 60)
            {
                errors["barcode"] = ["الباركود أطول من 60 حرف."];
            }
            else if (await items.BarcodeExistsAsync(barcode, itemIdBeingUpdated, cancellationToken))
            {
                errors["barcode"] = ["هذا الباركود مسجل لصنف آخر."];
            }
        }

        if (input.CompanyId is { } companyId && !await referenceData.CompanyExistsAsync(companyId, cancellationToken))
        {
            errors["companyId"] = ["الشركة المصنعة غير موجودة."];
        }

        var ingredientIds = input.ActiveIngredientIds.Distinct().ToList();
        if (ingredientIds.Count > 0)
        {
            var missing = await referenceData.FindMissingActiveIngredientIdsAsync(ingredientIds, cancellationToken);
            if (missing.Count > 0)
            {
                errors["activeIngredientIds"] = [$"مواد فعالة غير موجودة: {string.Join(", ", missing)}."];
            }
        }

        return errors;
    }
}
