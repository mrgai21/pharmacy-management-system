using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Inventory.Commands.AddStock;

/// <summary>
/// Records an opening stock batch by hand (US-05 initial inventory, US-09 adjustments).
/// Quantities are in the item's base unit.
/// </summary>
public sealed record AddStockCommand(
    int ItemId,
    int BranchId,
    string? Batch,
    DateTime ExpDate,
    decimal Quantity,
    decimal CostPerBaseUnit) : ICommand<StockBatchDto>;
