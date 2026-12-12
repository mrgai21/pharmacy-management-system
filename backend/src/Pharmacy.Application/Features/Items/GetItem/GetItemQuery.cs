using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Items.GetItem;

public sealed record GetItemQuery(int Id) : IQuery<ItemDetailDto>;
