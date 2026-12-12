using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Items.Queries.GetItem;

public sealed record GetItemQuery(int Id) : IQuery<ItemDetailDto>;
