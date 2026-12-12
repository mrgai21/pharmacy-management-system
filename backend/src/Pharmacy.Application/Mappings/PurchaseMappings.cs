using Pharmacy.Application.DTOs.Purchases;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class PurchaseMappings
{
    public static PurchaseDto ToDto(this PurchaseInvoice invoice)
    {
        var today = DateTime.UtcNow.Date;

        return new PurchaseDto(
            invoice.Id,
            invoice.SupplierInvoiceNo,
            invoice.SupplierId,
            invoice.Supplier?.Name ?? string.Empty,
            invoice.InvoiceDate,
            invoice.Branch?.Name ?? string.Empty,
            invoice.User?.Employee?.FullName ?? invoice.User?.UserName ?? string.Empty,
            invoice.Status,
            invoice.Status.ToArabic(),
            invoice.Notes,
            invoice.SubTotal,
            invoice.Discount,
            invoice.Expenses,
            invoice.Tax,
            invoice.TotalCost,
            invoice.Items
                .OrderBy(line => line.Id)
                .Select(line => new PurchaseLineDto(
                    line.Id,
                    line.ItemId,
                    line.Item?.Code ?? string.Empty,
                    line.Item?.NameAr ?? string.Empty,
                    line.UnitUsed,
                    line.UnitUsed.ToArabic(),
                    line.Quantity,
                    line.BonusQuantity,
                    line.CostUnit,
                    line.SellPrice,
                    line.TotalCost,
                    line.Batch,
                    line.ExpDate,
                    line.ExpDate.Date <= today))
                .ToList());
    }
}
