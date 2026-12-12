using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.Features.Suppliers.Queries.GetSupplierBalances;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Suppliers.Commands.RecordSupplierPayment;

public sealed class RecordSupplierPaymentCommandHandler
    : ICommandHandler<RecordSupplierPaymentCommand, SupplierBalanceDto>
{
    private readonly ISupplierRepository _suppliers;
    private readonly ICurrentUser _currentUser;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public RecordSupplierPaymentCommandHandler(
        ISupplierRepository suppliers,
        ICurrentUser currentUser,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _suppliers = suppliers;
        _currentUser = currentUser;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<SupplierBalanceDto>> HandleAsync(
        RecordSupplierPaymentCommand command,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        if (!SupplierBalancePolicy.IsValidAmount(command.Amount))
        {
            errors["amount"] = ["المبلغ لازم يكون أكبر من صفر وبمنزلتين عشريتين على الأكثر."];
        }

        var method = SupplierPaymentMethod.Cash;
        if (!string.IsNullOrWhiteSpace(command.Method) &&
            !Enum.TryParse(command.Method, ignoreCase: true, out method))
        {
            errors["method"] = ["طريقة الدفع غير معروفة."];
        }

        var supplier = await _suppliers.GetByIdAsync(command.SupplierId, cancellationToken);
        if (supplier is null)
        {
            errors["supplierId"] = ["المورد غير موجود."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var now = _clock.UtcNow;

        _suppliers.AddPayment(new SupplierPayment
        {
            SupplierId = command.SupplierId,
            PaymentDate = command.Date?.Date ?? now.Date,
            Amount = decimal.Round(command.Amount, 2),
            Method = method,
            Reference = string.IsNullOrWhiteSpace(command.Reference) ? null : command.Reference.Trim(),
            Notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim(),
            UserId = _currentUser.UserId ?? 0
        });

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var rows = await _suppliers.GetBalancesAsync(cancellationToken);
        var row = rows.FirstOrDefault(candidate => candidate.SupplierId == command.SupplierId);

        return row is null
            ? Error.NotFound($"لا يوجد مورد بالرقم {command.SupplierId}.")
            : GetSupplierBalancesQueryHandler.ToDto(row);
    }
}
