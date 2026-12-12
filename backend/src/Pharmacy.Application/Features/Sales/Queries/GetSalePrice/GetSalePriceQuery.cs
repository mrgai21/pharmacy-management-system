using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Sales.Queries.GetSalePrice;

/// <summary>Asks for the selling price of one item in each unit it can be sold in.</summary>
public sealed record GetSalePriceQuery(int ItemId) : IQuery<SalePriceDto>;
