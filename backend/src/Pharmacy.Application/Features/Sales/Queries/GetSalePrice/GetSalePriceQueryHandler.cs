using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.Queries.GetSalePrice;

public sealed class GetSalePriceQueryHandler : IQueryHandler<GetSalePriceQuery, SalePriceDto>
{
    private readonly IItemRepository _items;

    public GetSalePriceQueryHandler(IItemRepository items) => _items = items;

    public async Task<Result<SalePriceDto>> HandleAsync(
        GetSalePriceQuery query,
        CancellationToken cancellationToken)
    {
        var item = await _items.GetByIdAsync(query.ItemId, cancellationToken);

        if (item is null)
        {
            return Error.NotFound($"لا يوجد صنف بالرقم {query.ItemId}.");
        }

        var latest = await _items.GetLatestPurchasePriceAsync(item.Id, cancellationToken);
        var available = await _items.GetTotalQuantityAsync(item.Id, cancellationToken);

        var prices = new List<UnitPriceDto>();

        if (latest is { } price)
        {
            var purchaseFactor = item.GetBaseUnitFactor(price.UnitUsed) ?? 1;
            var pricePerBaseUnit = price.SellPrice / purchaseFactor;

            prices.AddRange(item.SellableUnits().Select(unit =>
            {
                var factor = item.GetBaseUnitFactor(unit) ?? 1;
                return new UnitPriceDto(unit, unit.ToArabic(), factor, Math.Round(pricePerBaseUnit * factor, 2));
            }));
        }

        return new SalePriceDto(
            item.Id,
            item.Code,
            item.NameAr,
            item.MinUnit,
            item.MinUnit.ToArabic(),
            available,
            item.RequiresPrescription,
            prices);
    }
}
