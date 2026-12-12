using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Inventory.Commands.ReconcileStock;

public sealed record ReconcileStockCommand(int StockId, decimal? ExpectedQuantity, decimal? CountedQuantity, string? Reason)
    : ICommand<StockAdjustmentDto>;
