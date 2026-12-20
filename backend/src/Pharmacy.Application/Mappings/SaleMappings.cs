using Pharmacy.Application.DTOs.Sales;
using Pharmacy.Application.Features.Settings;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class SaleMappings
{
    public static SaleDto ToDto(
        this SalesInvoice invoice,
        decimal? paidAmount = null,
        decimal? change = null,
        IReadOnlyDictionary<string, string?>? settings = null)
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
                item.StockAllocations
                    .Select(allocation => new SaleLineAllocationDto(
                        allocation.InventoryStock.Batch,
                        allocation.InventoryStock.ExpDate,
                        allocation.DedicatedQuantity))
                    .OrderBy(allocation => allocation.ExpDate)
                    .ToList()))
            .ToList();

        var grossAmount = lines.Sum(line => line.Subtotal + line.Discount);
        var netAmount = lines.Sum(line => line.Subtotal);

        return new SaleDto(
            invoice.Id,
            invoice.InvoiceNo,
            invoice.InvoiceDate,
            invoice.UserId,
            invoice.User?.Employee?.FullName ?? invoice.User?.UserName ?? string.Empty,
            invoice.BranchId,
            invoice.Branch?.Name ?? string.Empty,
            invoice.PaymentType,
            invoice.PaymentType.ToArabic(),
            netAmount,
            invoice.Discount,
            invoice.TotalAmount,
            paidAmount,
            change,
            lines,
            BuildReceipt(invoice, lines, grossAmount, netAmount, paidAmount, change, settings));
    }

    private static ReceiptDto BuildReceipt(
        SalesInvoice invoice,
        IReadOnlyList<SaleLineDto> lines,
        decimal grossAmount,
        decimal netAmount,
        decimal? paidAmount,
        decimal? change,
        IReadOnlyDictionary<string, string?>? settings)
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
            receiptLines,
            netAmount,
            invoice.Discount,
            invoice.TotalAmount,
            invoice.PaymentType,
            invoice.PaymentType.ToArabic(),
            paidAmount,
            change,
            settings?.GetValueOrDefault(SettingsPolicy.PharmacyPhone),
            settings?.GetValueOrDefault(SettingsPolicy.PharmacyAddress),
            settings?.GetValueOrDefault(SettingsPolicy.ReceiptFooter));
    }
}
