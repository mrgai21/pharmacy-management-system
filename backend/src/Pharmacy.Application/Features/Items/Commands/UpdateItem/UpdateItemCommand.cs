using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Items.Commands.UpdateItem;

/// <summary>Updates an item's editable fields. The code is immutable once assigned.</summary>
public sealed record UpdateItemCommand(int Id, ItemInput Item) : ICommand<ItemDetailDto>;
