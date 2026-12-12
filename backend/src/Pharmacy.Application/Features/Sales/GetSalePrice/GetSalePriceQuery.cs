using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Sales.GetSalePrice;

/// <summary>What the till needs to price one item: the price for each unit it can be sold in.</summary>
public sealed record UnitPriceDto(ItemUnit Unit, string UnitLabel, int Factor, decimal UnitPrice);

public sealed record SalePriceDto(
    int ItemId,
    string ItemCode,
    string ItemNameAr,
    ItemUnit MinUnit,
    string MinUnitLabel,
    decimal AvailableQuantity,
    bool RequiresPrescription,
    IReadOnlyList<UnitPriceDto> Prices);

public sealed record GetSalePriceQuery(int ItemId) : IQuery<SalePriceDto>;
