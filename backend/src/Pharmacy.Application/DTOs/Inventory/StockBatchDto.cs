using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.DTOs.Inventory;

/// <summary>One stock batch: a quantity of an item with one expiry date in one branch.</summary>
public sealed record StockBatchDto(
    int StockId,
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit MinUnit,
    string MinUnitLabel,
    string? Batch,
    DateTime ExpDate,
    decimal Quantity,
    decimal CostPerBaseUnit,
    int BranchId,
    string BranchName,
    bool IsExpired,
    int DaysToExpiry);
