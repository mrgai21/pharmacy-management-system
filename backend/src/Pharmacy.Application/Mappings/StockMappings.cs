using Pharmacy.Application.DTOs.Inventory;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class StockMappings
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
