namespace Pharmacy.Application.DTOs.Inventory;

public sealed record ReconcileStockRequest(decimal? ExpectedQuantity, decimal? CountedQuantity, string? Reason);

public sealed record StockAdjustmentDto(
    int Id,
    int StockId,
    decimal PreviousQuantity,
    decimal CountedQuantity,
    decimal Difference,
    string Reason,
    DateTime RecordedAt,
    string Employee);
