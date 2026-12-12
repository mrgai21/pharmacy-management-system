using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Purchases;

public sealed record SupplierDto(
    int Id,
    string Code,
    string Name,
    string? Phone,
    string? Address);

public sealed record PurchaseLineDto(
    int Id,
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit Unit,
    string UnitLabel,
    decimal Quantity,
    decimal CostUnit,
    decimal SellPrice,
    decimal TotalCost,
    string? Batch,
    DateTime ExpDate,
    bool IsExpired);

public sealed record PurchaseSummaryDto(
    int Id,
    string? SupplierInvoiceNo,
    string SupplierName,
    DateTime InvoiceDate,
    string BranchName,
    string UserName,
    PurchaseInvoiceStatus Status,
    string StatusLabel,
    decimal TotalCost,
    int LineCount);

public sealed record PurchaseDto(
    int Id,
    string? SupplierInvoiceNo,
    int SupplierId,
    string SupplierName,
    DateTime InvoiceDate,
    string BranchName,
    string UserName,
    PurchaseInvoiceStatus Status,
    string StatusLabel,
    string? Notes,
    decimal TotalCost,
    IReadOnlyList<PurchaseLineDto> Lines);
