using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Purchases.Queries.GetPurchase;

/// <summary>One purchase invoice with its lines and the batch each line created.</summary>
public sealed record GetPurchaseQuery(int Id) : IQuery<PurchaseDto>;
