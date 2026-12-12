using Pharmacy.Application.DTOs.Returns;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class ReturnMappings
{
    public static SalesReturnDto ToDto(this SalesReturn salesReturn) =>
        new(
            salesReturn.Id,
            salesReturn.OriginalInvoiceId,
            salesReturn.OriginalInvoice?.InvoiceNo ?? string.Empty,
            salesReturn.Date,
            salesReturn.OriginalInvoice?.Customer?.FullName,
            salesReturn.User?.Employee?.FullName ?? salesReturn.User?.UserName ?? string.Empty,
            salesReturn.RefundAmount,
            salesReturn.OriginalInvoice?.PaymentType ?? PaymentType.Cash,
            (salesReturn.OriginalInvoice?.PaymentType ?? PaymentType.Cash).ToArabic(),
            salesReturn.DebtReduction,
            salesReturn.CashRefund,
            salesReturn.Items
                .OrderBy(item => item.Id)
                .Select(item => new SalesReturnLineDto(
                    item.Id,
                    item.SalesInvoiceItemId,
                    item.SalesInvoiceItem?.Item?.NameAr ?? string.Empty,
                    item.Quantity,
                    item.SalesInvoiceItem?.SelectedUnit.ToArabic() ?? string.Empty,
                    // What the customer paid for one unit of this row, after every discount on the invoice.
                    item.Quantity > 0
                        ? Math.Round(item.RefundAmount / item.Quantity, 2)
                        : item.SalesInvoiceItem is { Quantity: > 0 } line
                            ? Math.Round(line.Subtotal / line.Quantity, 2)
                            : 0m,
                    item.RefundAmount,
                    item.Stock?.Batch,
                    item.Stock?.ExpDate ?? default,
                    item.Restocked))
                .ToList());

    public static GeneralReturnDto ToDto(this GeneralReturn generalReturn) =>
        new(
            generalReturn.Id,
            generalReturn.Date,
            generalReturn.User?.Employee?.FullName ?? generalReturn.User?.UserName ?? string.Empty,
            generalReturn.Items.Sum(item => Math.Round(item.Quantity * item.CostPerUnit, 2)),
            generalReturn.NetBalance,
            generalReturn.Settled,
            generalReturn.ExchangeInvoice?.InvoiceNo,
            generalReturn.Items
                .OrderBy(item => item.Id)
                .Select(item => new GeneralReturnLineDto(
                    item.Id,
                    item.ItemId,
                    item.Item?.Code ?? string.Empty,
                    item.Item?.NameAr ?? string.Empty,
                    item.Unit,
                    item.Unit.ToArabic(),
                    item.Quantity,
                    item.RetailPrice,
                    item.DiscountPercent,
                    item.CostPerUnit,
                    Math.Round(item.Quantity * item.CostPerUnit, 2),
                    item.ExpiryDate,
                    item.Stock?.Batch,
                    item.Stock is not null))
                .ToList());
}
