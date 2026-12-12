using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Returns;

public sealed record SalesReturnLineDto(
    int Id,
    int SalesInvoiceItemId,
    string ItemNameAr,
    decimal Quantity,
    string UnitLabel,
    decimal UnitPrice,
    decimal RefundAmount,
    string? Batch,
    DateTime ExpDate,
    bool Restocked);

public sealed record SalesReturnDto(
    int Id,
    int OriginalInvoiceId,
    string InvoiceNo,
    DateTime Date,
    string? CustomerName,
    string UserName,
    decimal RefundAmount,
    PaymentType RefundMethod,
    string RefundMethodLabel,
    decimal? DebtReduction,
    decimal? CashRefund,
    IReadOnlyList<SalesReturnLineDto> Lines);

public sealed record SalesReturnSummaryDto(
    int Id,
    string InvoiceNo,
    DateTime Date,
    string? CustomerName,
    string UserName,
    decimal RefundAmount,
    int LineCount);

public sealed record GeneralReturnLineDto(
    int Id,
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit Unit,
    string UnitLabel,
    decimal Quantity,
    decimal RetailPrice,
    decimal DiscountPercent,
    decimal CostPerUnit,
    decimal TotalValue,
    DateTime ExpiryDate,
    string? Batch,
    bool AddedToStock);

public sealed record GeneralReturnDto(
    int Id,
    DateTime Date,
    string UserName,
    decimal TotalValue,
    decimal NetBalance,
    bool Settled,
    string? ExchangeInvoiceNo,
    IReadOnlyList<GeneralReturnLineDto> Lines);

public sealed record GeneralReturnSummaryDto(
    int Id,
    DateTime Date,
    string UserName,
    decimal TotalValue,
    decimal NetBalance,
    bool Settled,
    int LineCount);
