using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Items.Queries.GetItemByBarcode;

public sealed class GetItemByBarcodeQueryHandler
    : IQueryHandler<GetItemByBarcodeQuery, ItemSummaryDto>
{
    private readonly IItemRepository _items;

    public GetItemByBarcodeQueryHandler(IItemRepository items) => _items = items;

    public async Task<Result<ItemSummaryDto>> HandleAsync(
        GetItemByBarcodeQuery query,
        CancellationToken cancellationToken)
    {
        var barcode = query.Barcode?.Trim();

        if (string.IsNullOrEmpty(barcode))
        {
            return Error.Validation("barcode", "الباركود فارغ.");
        }

        var item = await _items.GetByBarcodeAsync(barcode, cancellationToken);

        if (item is null)
        {
            return Error.NotFound("لا يوجد صنف بهذا الباركود.");
        }

        var totals = await _items.GetTotalQuantitiesAsync([item.Id], cancellationToken);

        return item.ToSummary(totals.GetValueOrDefault(item.Id));
    }
}
