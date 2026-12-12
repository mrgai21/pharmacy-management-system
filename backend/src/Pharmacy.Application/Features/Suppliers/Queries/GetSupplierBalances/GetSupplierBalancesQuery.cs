using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Suppliers.Queries.GetSupplierBalances;

/// <summary>Every supplier with what it is owed: invoices less payments (US-12).</summary>
public sealed record GetSupplierBalancesQuery : IQuery<IReadOnlyList<SupplierBalanceDto>>;
