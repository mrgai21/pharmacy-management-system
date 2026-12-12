using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Sales.Queries.GetSale;

/// <summary>One sale with its lines, the batches each line came from, and its receipt data.</summary>
public sealed record GetSaleQuery(int Id) : IQuery<SaleDto>;
