using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Features.Items.Commands.CreateItem;

public sealed class CreateItemCommandHandler : ICommandHandler<CreateItemCommand, ItemDetailDto>
{
    private readonly IItemRepository _items;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IUnitOfWork _unitOfWork;

    public CreateItemCommandHandler(
        IItemRepository items,
        IReferenceDataRepository referenceData,
        IUnitOfWork unitOfWork)
    {
        _items = items;
        _referenceData = referenceData;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ItemDetailDto>> HandleAsync(
        CreateItemCommand command,
        CancellationToken cancellationToken)
    {
        var input = command.Item;

        var errors = await ItemInputValidator.ValidateAsync(
            input,
            itemIdBeingUpdated: null,
            _items,
            _referenceData,
            cancellationToken);

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var item = new Item
        {
            Code = await _items.GenerateNextCodeAsync(cancellationToken),
            NameAr = input.NameAr.Trim(),
            NameEn = string.IsNullOrWhiteSpace(input.NameEn) ? null : input.NameEn.Trim(),
            Barcode = string.IsNullOrWhiteSpace(input.Barcode) ? null : input.Barcode.Trim(),
            Category = input.Category,
            SubCategory = input.SubCategory,
            UsageMethod = input.UsageMethod,
            Origin = input.Origin,
            MaxUnit = input.MaxUnit,
            MidUnit = input.MidUnit,
            MinUnit = input.MinUnit,
            MaxToMidAmount = input.MaxToMidAmount,
            MidToMinAmount = input.MidToMinAmount,
            IsSellingSuspended = input.IsSellingSuspended,
            IsPurchasingSuspended = input.IsPurchasingSuspended,
            RequiresPrescription = input.RequiresPrescription,
            MinStockLevel = input.MinStockLevel,
            CompanyId = input.CompanyId,
            ActiveIngredients = input.ActiveIngredientIds
                .Distinct()
                .Select(id => new ItemActiveIngredient { ActiveIngredientId = id })
                .ToList()
        };

        _items.Add(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _items.GetByIdAsync(item.Id, cancellationToken);

        return created!.ToDetail(0m);
    }
}
