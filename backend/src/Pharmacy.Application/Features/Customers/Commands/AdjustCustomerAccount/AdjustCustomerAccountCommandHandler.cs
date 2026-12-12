using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Application.Features.Customers.Queries.GetCustomerAccount;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Customers.Commands.AdjustCustomerAccount;

public sealed class AdjustCustomerAccountCommandHandler
    : ICommandHandler<AdjustCustomerAccountCommand, CustomerAccountDto>
{
    private readonly ICustomerRepository _customers;
    private readonly ICustomerCreditRepository _credit;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly ISender _sender;

    public AdjustCustomerAccountCommandHandler(
        ICustomerRepository customers,
        ICustomerCreditRepository credit,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IDateTimeProvider clock,
        ISender sender)
    {
        _customers = customers;
        _credit = credit;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _clock = clock;
        _sender = sender;
    }

    public async Task<Result<CustomerAccountDto>> HandleAsync(
        AdjustCustomerAccountCommand command,
        CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            return Error.Unauthorized("يجب تسجيل الدخول لإجراء التسوية.");
        }

        var customer = await _customers.GetWithConditionsAsync(command.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound($"لا يوجد عميل بالرقم {command.CustomerId}.");
        }

        var errors = new Dictionary<string, string[]>();

        if (command.Amount == 0)
        {
            errors["amount"] = ["قيمة التسوية لا يمكن أن تكون صفراً."];
        }

        if (string.IsNullOrWhiteSpace(command.Note))
        {
            errors["note"] = ["اكتب سبب التسوية."];
        }
        else if (command.Note.Trim().Length > 300)
        {
            errors["note"] = ["سبب التسوية أطول من 300 حرف."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        var now = _clock.UtcNow;
        var note = command.Note.Trim();

        _credit.Add(new CustomerCreditEntry
        {
            CustomerId = customer.Id,
            EntryDate = now,
            Type = CustomerCreditEntryType.Adjustment,
            Amount = decimal.Round(command.Amount, 2),
            Reference = "تسوية يدوية",
            UserId = userId,
            Note = note,
            CreatedAt = now
        });

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _sender.SendAsync(new GetCustomerAccountQuery(customer.Id, null, null), cancellationToken);
    }
}
