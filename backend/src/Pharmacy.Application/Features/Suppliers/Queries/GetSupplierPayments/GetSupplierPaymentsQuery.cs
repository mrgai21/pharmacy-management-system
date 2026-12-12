using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Suppliers.Queries.GetSupplierPayments;

/// <summary>The payments made to one supplier, newest first.</summary>
public sealed record GetSupplierPaymentsQuery(int SupplierId) : IQuery<IReadOnlyList<SupplierPaymentDto>>;
