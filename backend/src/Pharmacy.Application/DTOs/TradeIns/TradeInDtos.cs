using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.TradeIns;

public sealed record TradeInLineDto(
    int ItemId,
    string ItemName,
    ItemUnit Unit,
    string UnitLabel,
    decimal Quantity,
    DateTime ExpDate,
    string Batch,
    decimal AgreedUnitPrice,
    decimal LineTotal);

/// <summary>One exchange as the receipt and the record show it.</summary>
public sealed record TradeInDto(
    int Id,
    DateTime Date,
    int? CustomerId,
    string? CustomerName,
    string? CustomerPhone,
    string BranchName,
    string UserName,
    string? SalesInvoiceNo,
    decimal IncomingTotal,
    decimal OutgoingTotal,
    decimal NetAmount,
    string BalanceLabel,
    bool IsDueToCustomer,
    string? Notes,
    IReadOnlyList<TradeInLineDto> Incoming,
    IReadOnlyList<TradeInLineDto> Outgoing);
