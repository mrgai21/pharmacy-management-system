using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Application.Features.Customers.Queries.GetCustomerAccount;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Customers.Commands.RecordCustomerPayment;

public sealed class RecordCustomerPaymentCommandHandler
    : ICommandHandler<RecordCustomerPaymentCommand, CustomerAccountDto>
{
    private readonly ICustomerRepository _customers;
    private readonly ICustomerCreditRepository _credit;
    private readonly IShiftRepository _shifts;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly ISender _sender;

    public RecordCustomerPaymentCommandHandler(
        ICustomerRepository customers,
        ICustomerCreditRepository credit,
        IShiftRepository shifts,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IDateTimeProvider clock,
        ISender sender)
    {
        _customers = customers;
        _credit = credit;
        _shifts = shifts;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
        _sender = sender;
    }

    public async Task<Result<CustomerAccountDto>> HandleAsync(
        RecordCustomerPaymentCommand command,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لتسجيل الدفعة.");
        }

        var customer = await _customers.GetWithConditionsAsync(command.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound($"لا يوجد عميل بالرقم {command.CustomerId}.");
        }

        if (command.Method is not (PaymentType.Cash or PaymentType.Visa))
        {
            return Error.Validation("method", "طريقة التحصيل تكون نقداً أو فيزا.");
        }

        var balance = await _credit.GetBalanceAsync(customer.Id, cancellationToken);

        if (CustomerCreditPolicy.ValidatePayment(command.Amount, balance) is { } paymentError)
        {
            return Error.Validation("amount", paymentError);
        }

        Shift? shift = null;

        if (command.Method == PaymentType.Cash)
        {
            shift = await _shifts.GetOpenShiftForUserAsync(userId, cancellationToken);

            if (shift is null)
            {
                return Error.Validation("shift", "افتح وردية أولاً: التحصيل النقدي يدخل درج الوردية.");
            }
        }

        var now = _clock.UtcNow;
        var amount = decimal.Round(command.Amount, 2);

        _credit.Add(new CustomerCreditEntry
        {
            CustomerId = customer.Id,
            EntryDate = now,
            Type = CustomerCreditEntryType.Payment,
            Amount = -amount,
            Reference = await _credit.NextReceiptNumberAsync(now, cancellationToken),
            ShiftId = shift?.Id,
            UserId = userId,
            Note = string.IsNullOrWhiteSpace(command.Note) ? null : command.Note.Trim(),
            CreatedAt = now
        });

        if (shift is not null)
        {
            _shifts.AddCashDrawerTransaction(new CashDrawerTransaction
            {
                ShiftId = shift.Id,
                Type = CashDrawerTransactionType.Receipt,
                Amount = amount
            });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _sender.SendAsync(new GetCustomerAccountQuery(customer.Id, null, null), cancellationToken);
    }
}
