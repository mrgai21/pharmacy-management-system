using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Sales;

public sealed record SaleLineAllocationDto(string? Batch, DateTime ExpDate, decimal Quantity);

public sealed record SaleLineDto(
    int SalesInvoiceItemId,
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit SelectedUnit,
    string SelectedUnitLabel,
    decimal Quantity,
    decimal BaseQuantity,
    decimal UnitPrice,
    decimal Discount,
    decimal Subtotal,
    int? PrescriptionId,
    IReadOnlyList<SaleLineAllocationDto> Allocations,
    decimal ReturnedQuantity,
    decimal RemainingQuantity);

/// <summary>Everything the receipt shows, so the till can print it without a second request.</summary>
public sealed record ReceiptDto(
    string PharmacyName,
    string InvoiceNo,
    DateTime IssuedAt,
    string CashierName,
    string BranchName,
    string? CustomerName,
    IReadOnlyList<ReceiptLineDto> Lines,
    decimal Subtotal,
    decimal Discount,
    decimal Total,
    PaymentType PaymentType,
    string PaymentTypeLabel,
    decimal? PaidAmount,
    decimal? Change,
    decimal? OnAccount,
    string? PharmacyPhone,
    string? PharmacyAddress,
    string? Footer);

public sealed record ReceiptLineDto(
    string ItemName,
    string UnitLabel,
    decimal Quantity,
    decimal UnitPrice,
    decimal Discount,
    decimal LineTotal,
    string Text);

public sealed record SaleDto(
    int Id,
    string InvoiceNo,
    DateTime InvoiceDate,
    int? CustomerId,
    string? CustomerName,
    int UserId,
    string CashierName,
    int BranchId,
    string BranchName,
    int ShiftId,
    PaymentType PaymentType,
    string PaymentTypeLabel,
    SalesInvoiceStatus? Status,
    decimal Subtotal,
    decimal Discount,
    decimal TotalAmount,
    decimal? PaidAmount,
    decimal? Change,
    decimal? OnAccount,
    IReadOnlyList<SaleLineDto> Lines,
    ReceiptDto Receipt);

/// <summary>A row of the sales history table.</summary>
public sealed record SaleSummaryDto(
    int Id,
    string InvoiceNo,
    DateTime InvoiceDate,
    string? CustomerName,
    string CashierName,
    PaymentType PaymentType,
    string PaymentTypeLabel,
    decimal TotalAmount,
    decimal Discount,
    int ItemCount,
    SalesInvoiceStatus? Status,
    string? StatusLabel);

/// <summary>What the till needs to price one item: the price for each unit it can be sold in.</summary>
public sealed record UnitPriceDto(ItemUnit Unit, string UnitLabel, int Factor, decimal UnitPrice);

public sealed record SalePriceDto(
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit MinUnit,
    string MinUnitLabel,
    decimal AvailableQuantity,
    bool RequiresPrescription,
    IReadOnlyList<UnitPriceDto> Prices);

/// <summary>The three cards above the sales table.</summary>
public sealed record SalesSummaryDto(int SalesCount, decimal TotalAmount, decimal AverageSale);
