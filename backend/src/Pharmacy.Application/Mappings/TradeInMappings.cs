using Pharmacy.Application.DTOs.TradeIns;
using Pharmacy.Application.Features.TradeIns;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Mappings;

public static class TradeInMappings
{
    public static TradeInDto ToDto(this TradeIn tradeIn) => new(
        tradeIn.Id,
        tradeIn.Date,
        tradeIn.CustomerId,
        tradeIn.Customer?.FullName,
        tradeIn.Customer?.Phone,
        tradeIn.Branch?.Name ?? string.Empty,
        tradeIn.User?.Employee?.FullName ?? tradeIn.User?.UserName ?? string.Empty,
        tradeIn.SalesInvoice?.InvoiceNo,
        tradeIn.IncomingTotal,
        tradeIn.OutgoingTotal,
        tradeIn.NetAmount,
        TradeInBalance.Describe(tradeIn.NetAmount),
        tradeIn.NetAmount > 0,
        tradeIn.Notes,
        tradeIn.Items.OrderBy(item => item.Id).Select(item => new TradeInLineDto(
            item.ItemId,
            item.Item?.NameAr ?? string.Empty,
            item.Unit,
            item.Unit.ToArabic(),
            item.Quantity,
            item.ExpDate,
            item.Batch,
            item.AgreedUnitPrice,
            item.LineTotal)).ToList(),
        tradeIn.SalesInvoice?.Items.OrderBy(line => line.Id).Select(line => new TradeInLineDto(
            line.ItemId,
            line.Item?.NameAr ?? string.Empty,
            line.SelectedUnit,
            line.SelectedUnit.ToArabic(),
            line.Quantity,
            line.SalesInvoice.InvoiceDate,
            string.Empty,
            line.UnitPrice,
            line.Subtotal)).ToList() ?? []);
}
