using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Suppliers.Queries.GetSuppliers;

/// <summary>Every supplier the pharmacy buys from.</summary>
public sealed record GetSuppliersQuery : IQuery<IReadOnlyList<SupplierDto>>;
