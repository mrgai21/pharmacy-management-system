using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Purchases;

public sealed record SupplierDto(
    int Id,
    string Code,
    string Name,
    string? Phone,
    string? Address,
    string? Phone2,
    string? BranchCode,
    bool IsActive);

public sealed record SaveSupplierRequest(string? Code, string? Name, string? Phone, string? Phone2,
    string? Address, string? BranchCode, bool IsActive = true);

public sealed record PurchaseLineDto(
    int Id,
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit Unit,
    string UnitLabel,
    decimal Quantity,
    decimal BonusQuantity,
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
    decimal SubTotal,
    decimal Discount,
    decimal Expenses,
    decimal Tax,
    decimal TotalCost,
    IReadOnlyList<PurchaseLineDto> Lines);
