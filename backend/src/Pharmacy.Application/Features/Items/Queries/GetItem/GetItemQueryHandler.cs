using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Items.Queries.GetItem;

public sealed class GetItemQueryHandler : IQueryHandler<GetItemQuery, ItemDetailDto>
{
    private readonly IItemRepository _items;

    public GetItemQueryHandler(IItemRepository items) => _items = items;

    public async Task<Result<ItemDetailDto>> HandleAsync(GetItemQuery query, CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(query.Id, cancellationToken);

        if (item is null)
        {
            return Error.NotFound($"لا يوجد صنف بالرقم {query.Id}.");
        }

        var total = await _items.GetTotalQuantityAsync(item.Id, cancellationToken);

        return item.ToDetail(total);
    }
}
