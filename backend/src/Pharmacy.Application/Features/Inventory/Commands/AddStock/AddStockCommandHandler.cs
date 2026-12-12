using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Inventory.Commands.AddStock;

public sealed class AddStockCommandHandler : ICommandHandler<AddStockCommand, StockBatchDto>
{
    private readonly IInventoryStockRepository _stock;
    private readonly IItemRepository _items;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public AddStockCommandHandler(
        IInventoryStockRepository stock,
        IItemRepository items,
        IReferenceDataRepository referenceData,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _stock = stock;
        _items = items;
        _referenceData = referenceData;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<StockBatchDto>> HandleAsync(
        AddStockCommand command,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (command.Quantity <= 0)
        {
            errors["quantity"] = ["الكمية يجب أن تكون أكبر من صفر."];
        }

        if (command.CostPerBaseUnit < 0)
        {
            errors["costPerBaseUnit"] = ["تكلفة الوحدة لا يمكن أن تكون سالبة."];
        }

        if (command.ExpDate == default)
        {
            errors["expDate"] = ["تاريخ انتهاء الصلاحية مطلوب."];
        }

        var item = await _items.GetByIdAsync(command.ItemId, cancellationToken);
        if (item is null)
        {
            errors["itemId"] = ["الصنف غير موجود."];
        }

        if (!await _referenceData.BranchExistsAsync(command.BranchId, cancellationToken))
        {
            errors["branchId"] = ["الفرع غير موجود."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var batch = string.IsNullOrWhiteSpace(command.Batch) ? null : command.Batch.Trim();
        var expDate = command.ExpDate.Date;

        // The same batch number and expiry is the same physical stock: add to it instead of
        // creating a second row that would split the quantity in two.
        var existing = await _stock.FindBatchAsync(command.ItemId, command.BranchId, batch, expDate, cancellationToken);

        InventoryStock stock;

        if (existing is not null)
        {
            existing.Quantity += command.Quantity;
            existing.CostPerBaseUnit = command.CostPerBaseUnit;
            stock = existing;
        }
        else
        {
            stock = new InventoryStock
            {
                ItemId = command.ItemId,
                BranchId = command.BranchId,
                Batch = batch,
                ExpDate = expDate,
                Quantity = command.Quantity,
                CostPerBaseUnit = command.CostPerBaseUnit
            };

            _stock.Add(stock);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = (await _stock.GetBatchesAsync(
            new StockQuery(command.ItemId, command.BranchId, true, 1, 1),
            cancellationToken)).FirstOrDefault(b => b.Id == stock.Id);

        return saved!.ToDto(_clock.UtcNow);
    }
}
