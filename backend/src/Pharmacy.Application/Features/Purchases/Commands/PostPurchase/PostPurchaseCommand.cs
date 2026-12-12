using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Purchases;
using Pharmacy.Application.Mappings;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Purchases.Commands.PostPurchase;

/// <summary>Posts a draft invoice: its lines go into stock as batches, and it becomes history.</summary>
public sealed record PostPurchaseCommand(int Id) : ICommand<PurchaseDto>;

public sealed class PostPurchaseCommandHandler : ICommandHandler<PostPurchaseCommand, PurchaseDto>
{
    private readonly IPurchaseRepository _purchases;
    private readonly IInventoryStockRepository _stocks;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public PostPurchaseCommandHandler(
        IPurchaseRepository purchases,
        IInventoryStockRepository stocks,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _purchases = purchases;
        _stocks = stocks;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<PurchaseDto>> HandleAsync(
        PostPurchaseCommand command,
        CancellationToken cancellationToken)
    {
        var invoice = await _purchases.GetForUpdateAsync(command.Id, cancellationToken);

        if (invoice is null)
        {
            return Error.NotFound($"لا توجد فاتورة شراء بالرقم {command.Id}.");
        }

        if (PurchaseDraftPolicy.ValidatePost(invoice, _clock.UtcNow.Date) is { } error)
        {
            return error;
        }

        foreach (var line in invoice.Items)
        {
            var factor = line.Item?.GetBaseUnitFactor(line.UnitUsed) ?? 1m;

            _stocks.Add(new InventoryStock
            {
                ItemId = line.ItemId,
                BranchId = invoice.BranchId,
                PurchaseInvoiceItem = line,
                Batch = line.Batch,
                ExpDate = line.ExpDate,
                Quantity = PurchaseInvoiceTotals.StockedBaseQuantity(line.Quantity, line.BonusQuantity, factor),
                CostPerBaseUnit = factor <= 0 ? line.CostUnit : line.CostUnit / factor
            });
        }

        invoice.Status = PurchaseInvoiceStatus.Completed;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _purchases.GetByIdAsync(invoice.Id, cancellationToken);

        return saved!.ToDto();
    }
}
