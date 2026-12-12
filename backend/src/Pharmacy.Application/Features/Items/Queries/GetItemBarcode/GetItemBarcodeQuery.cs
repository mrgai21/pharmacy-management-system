using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Items.Queries.GetItemBarcode;

/// <summary>What a printed label needs: the value on the bars and the two lines under them.</summary>
public sealed record ItemBarcodeDto(string Value, string ItemCode, string ItemNameAr, string Svg);

/// <summary>
/// The barcode of one item as a drawing. An item without its own barcode is labelled with its item
/// code, so every item can carry a scannable label.
/// </summary>
public sealed record GetItemBarcodeQuery(int ItemId) : IQuery<ItemBarcodeDto>;

public sealed class GetItemBarcodeQueryHandler : IQueryHandler<GetItemBarcodeQuery, ItemBarcodeDto>
{
    private readonly IItemRepository _items;

    public GetItemBarcodeQueryHandler(IItemRepository items) => _items = items;

    public async Task<Result<ItemBarcodeDto>> HandleAsync(
        GetItemBarcodeQuery query,
        CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(query.ItemId, cancellationToken);

        if (item is null)
        {
            return Error.NotFound($"لا يوجد صنف بالرقم {query.ItemId}.");
        }

        var value = string.IsNullOrWhiteSpace(item.Barcode) ? item.Code : item.Barcode.Trim();

        if (!Code128Barcode.IsEncodable(value))
        {
            return Error.Validation("barcode", "باركود الصنف يحتوي حروفاً لا يمكن طباعتها في الباركود.");
        }

        return new ItemBarcodeDto(value, item.Code, item.NameAr, Code128Barcode.ToSvg(value));
    }
}
