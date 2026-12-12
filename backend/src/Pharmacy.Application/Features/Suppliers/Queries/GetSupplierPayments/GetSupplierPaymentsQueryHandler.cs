using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Suppliers.Queries.GetSupplierPayments;

public sealed class GetSupplierPaymentsQueryHandler
    : IQueryHandler<GetSupplierPaymentsQuery, IReadOnlyList<SupplierPaymentDto>>
{
    private readonly ISupplierRepository _suppliers;

    public GetSupplierPaymentsQueryHandler(ISupplierRepository suppliers) => _suppliers = suppliers;

    public async Task<Result<IReadOnlyList<SupplierPaymentDto>>> HandleAsync(
        GetSupplierPaymentsQuery query,
        CancellationToken cancellationToken)
    {
        if (await _suppliers.GetByIdAsync(query.SupplierId, cancellationToken) is null)
        {
            return Error.NotFound($"لا يوجد مورد بالرقم {query.SupplierId}.");
        }

        var payments = await _suppliers.ListPaymentsAsync(query.SupplierId, cancellationToken);

        return payments
            .Select(payment => new SupplierPaymentDto(
                payment.Id,
                payment.PaymentDate,
                payment.Amount,
                payment.Method.ToString(),
                payment.Method.ToArabic(),
                payment.Reference,
                payment.Notes,
                payment.User.Employee != null ? payment.User.Employee.FullName : payment.User.UserName))
            .ToList();
    }
}
