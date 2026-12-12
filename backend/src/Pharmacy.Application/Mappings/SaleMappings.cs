using Pharmacy.Application.DTOs.Sales;
using Pharmacy.Application.Features.Settings;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class SaleMappings
{
    /// <summary>
    /// How much of a sale line already came back, in the unit it was sold in. The return records keep
    /// base units, so the conversion is made here where the line's unit is known.
    /// </summary>
    private static decimal ReturnedInUnit(SalesInvoiceItem item)
    {
        var returnedBase = item.SalesReturnItems.Sum(returnItem => returnItem.Quantity);
        var factor = item.Item?.GetBaseUnitFactor(item.SelectedUnit) ?? 1m;

        return factor <= 0 ? returnedBase : Math.Round(returnedBase / factor, 3);
    }

    public static SaleDto ToDto(
        this SalesInvoice invoice,
        decimal? paidAmount = null,
        decimal? change = null,
        IReadOnlyDictionary<string, string?>? settings = null,
        decimal? onAccount = null)
    {
        var lines = invoice.Items
            .OrderBy(item => item.Id)
            .Select(item => new SaleLineDto(
                item.Id,
                item.ItemId,
                item.Item.Code,
                item.Item.NameAr,
                item.SelectedUnit,
                item.SelectedUnit.ToArabic(),
                item.Quantity,
                item.Item.GetBaseUnitFactor(item.SelectedUnit) is { } factor ? item.Quantity * factor : item.Quantity,
                item.UnitPrice,
                item.Discount,
                item.Subtotal,
                item.PrescriptionId,
                item.StockAllocations
                    .Select(allocation => new SaleLineAllocationDto(
                        allocation.InventoryStock.Batch,
                        allocation.InventoryStock.ExpDate,
                        allocation.DedicatedQuantity))
                    .OrderBy(allocation => allocation.ExpDate)
                    .ToList(),
                ReturnedInUnit(item),
                Math.Max(0m, item.Quantity - ReturnedInUnit(item))))
            .ToList();

        var grossAmount = lines.Sum(line => line.Subtotal + line.Discount);
        var netAmount = lines.Sum(line => line.Subtotal);

        return new SaleDto(
            invoice.Id,
            invoice.InvoiceNo,
            invoice.InvoiceDate,
            invoice.CustomerId,
            invoice.Customer?.FullName,
            invoice.UserId,
            invoice.User?.Employee?.FullName ?? invoice.User?.UserName ?? string.Empty,
            invoice.BranchId,
            invoice.Branch?.Name ?? string.Empty,
            invoice.ShiftId,
            invoice.PaymentType,
            invoice.PaymentType.ToArabic(),
            invoice.Status,
            netAmount,
            invoice.Discount,
            invoice.TotalAmount,
            paidAmount,
            change,
            onAccount,
            lines,
            BuildReceipt(invoice, lines, grossAmount, netAmount, paidAmount, change, settings, onAccount));
    }

    private static ReceiptDto BuildReceipt(
        SalesInvoice invoice,
        IReadOnlyList<SaleLineDto> lines,
        decimal grossAmount,
        decimal netAmount,
        decimal? paidAmount,
        decimal? change,
        IReadOnlyDictionary<string, string?>? settings,
        decimal? onAccount)
    {
        var receiptLines = lines
            .Select(line => new ReceiptLineDto(
                line.ItemNameAr,
                line.SelectedUnitLabel,
                line.Quantity,
                line.UnitPrice,
                line.Discount,
                line.Subtotal,
                $"{line.Quantity:0.##} {line.SelectedUnitLabel} × {line.UnitPrice:0.00} = {line.Subtotal:0.00}"))
            .ToList();

        return new ReceiptDto(
            settings?.GetValueOrDefault(SettingsPolicy.PharmacyName) ?? "صيدلية",
            invoice.InvoiceNo,
            invoice.InvoiceDate,
            invoice.User?.Employee?.FullName ?? invoice.User?.UserName ?? string.Empty,
            invoice.Branch?.Name ?? string.Empty,
            invoice.Customer?.FullName,
            receiptLines,
            netAmount,
            invoice.Discount,
            invoice.TotalAmount,
            invoice.PaymentType,
            invoice.PaymentType.ToArabic(),
            paidAmount,
            change,
            onAccount,
            settings?.GetValueOrDefault(SettingsPolicy.PharmacyPhone),
            settings?.GetValueOrDefault(SettingsPolicy.PharmacyAddress),
            settings?.GetValueOrDefault(SettingsPolicy.ReceiptFooter));
    }
}
