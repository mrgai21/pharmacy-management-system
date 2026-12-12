using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Inventory;

/// <summary>One stock batch: a quantity of an item with one expiry date in one branch.</summary>
public sealed record StockBatchDto(
    int StockId,
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit MinUnit,
    string MinUnitLabel,
    string? Batch,
    DateTime ExpDate,
    decimal Quantity,
    decimal CostPerBaseUnit,
    int BranchId,
    string BranchName,
    bool IsExpired,
    int DaysToExpiry);

internal static class StockMappings
{
    public static StockBatchDto ToDto(this InventoryStock stock, DateTime utcNow)
    {
        var expDate = stock.ExpDate.Date;
        var today = utcNow.Date;

        return new StockBatchDto(
            stock.Id,
            stock.ItemId,
            stock.Item.Code,
            stock.Item.NameAr,
            stock.Item.MinUnit,
            stock.Item.MinUnit.ToArabic(),
            stock.Batch,
            stock.ExpDate,
            stock.Quantity,
            stock.CostPerBaseUnit,
            stock.BranchId,
            stock.Branch.Name,
            expDate < today,
            (int)(expDate - today).TotalDays);
    }
}
