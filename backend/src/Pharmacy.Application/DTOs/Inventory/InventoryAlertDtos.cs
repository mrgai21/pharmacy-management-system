using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.DTOs.Inventory;

public sealed record InventoryAlertDto(int Id, InventoryAlertKind Kind, int ItemId, string ItemName, string Branch,
    decimal Quantity, string Unit, int? MinimumQuantity, string? Batch, DateTime? Expiry, DateTime RaisedAt,
    DateTime? ResolvedAt, bool IsRead);

public sealed record ReorderSuggestionDto(int ItemId, string ItemName, string ItemCode, int BranchId, string Branch,
    decimal SellableQuantity, int MinimumQuantity, decimal SuggestedQuantity, string Unit);
