using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Items.Commands.UpdateItem;

public sealed class UpdateItemCommandHandler : ICommandHandler<UpdateItemCommand, ItemDetailDto>
{
    private readonly IItemRepository _items;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateItemCommandHandler(
        IItemRepository items,
        IReferenceDataRepository referenceData,
        IUnitOfWork unitOfWork)
    {
        _items = items;
        _referenceData = referenceData;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ItemDetailDto>> HandleAsync(
        UpdateItemCommand command,
        CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(command.Id, cancellationToken);

        if (item is null)
        {
            return Error.NotFound($"لا يوجد صنف بالرقم {command.Id}.");
        }

        var input = command.Item;

        var errors = await ItemInputValidator.ValidateAsync(
            input,
            item.Id,
            _items,
            _referenceData,
            cancellationToken);

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        item.NameAr = input.NameAr.Trim();
        item.NameEn = string.IsNullOrWhiteSpace(input.NameEn) ? null : input.NameEn.Trim();
        item.Barcode = string.IsNullOrWhiteSpace(input.Barcode) ? null : input.Barcode.Trim();
        item.Category = input.Category;
        item.SubCategory = input.SubCategory;
        item.UsageMethod = input.UsageMethod;
        item.Origin = input.Origin;
        item.MaxUnit = input.MaxUnit;
        item.MidUnit = input.MidUnit;
        item.MinUnit = input.MinUnit;
        item.MaxToMidAmount = input.MaxToMidAmount;
        item.MidToMinAmount = input.MidToMinAmount;
        item.IsSellingSuspended = input.IsSellingSuspended;
        item.IsPurchasingSuspended = input.IsPurchasingSuspended;
        item.RequiresPrescription = input.RequiresPrescription;
        item.MinStockLevel = input.MinStockLevel;
        item.CompanyId = input.CompanyId;

        var wanted = input.ActiveIngredientIds.Distinct().ToHashSet();
        var current = item.ActiveIngredients.ToList();

        foreach (var link in current.Where(l => !wanted.Contains(l.ActiveIngredientId)))
        {
            item.ActiveIngredients.Remove(link);
        }

        foreach (var id in wanted.Where(id => current.All(l => l.ActiveIngredientId != id)))
        {
            item.ActiveIngredients.Add(new ItemActiveIngredient { ActiveIngredientId = id });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var total = await _items.GetTotalQuantityAsync(item.Id, cancellationToken);

        var updated = await _items.GetByIdAsync(item.Id, cancellationToken);

        return updated!.ToDetail(total);
    }
}
