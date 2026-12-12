using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public UpdateCustomerCommandHandler(
        ICustomerRepository customers,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<CustomerDto>> HandleAsync(
        UpdateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var customer = await _customers.GetWithConditionsAsync(command.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound($"لا يوجد عميل بالرقم {command.CustomerId}.");
        }

        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(command.FullName))
        {
            errors["fullName"] = ["اسم المريض مطلوب."];
        }
        else if (command.FullName.Trim().Length > 200)
        {
            errors["fullName"] = ["اسم المريض أطول من 200 حرف."];
        }

        var unknown = command.ChronicDiseases.Where(disease => !Enum.IsDefined(disease)).Distinct().ToList();

        if (unknown.Count > 0)
        {
            errors["chronicDiseases"] = [$"أمراض غير معروفة: {string.Join(", ", unknown)}."];
        }

        if (!CustomerCreditPolicy.IsValidLimit(command.CreditLimit))
        {
            errors["creditLimit"] = ["أدخل حد ائتمان موجباً وصالحاً بالجنيه، بمنزلتين عشريتين على الأكثر."];
        }

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        customer.FullName = command.FullName.Trim();
        customer.Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim();
        customer.Phone2 = string.IsNullOrWhiteSpace(command.Phone2) ? null : command.Phone2.Trim();
        customer.Address = string.IsNullOrWhiteSpace(command.Address) ? null : command.Address.Trim();
        customer.IsActive = command.IsActive;
        customer.CreditLimit = decimal.Round(command.CreditLimit, 2);

        var wanted = command.ChronicDiseases.Distinct().ToList();
        var current = customer.Conditions.ToList();

        foreach (var condition in current.Where(condition => !wanted.Contains(condition.ChronicDisease)))
        {
            customer.Conditions.Remove(condition);
        }

        foreach (var disease in wanted.Where(disease => current.All(condition => condition.ChronicDisease != disease)))
        {
            customer.Conditions.Add(new CustomerCondition
            {
                CustomerId = customer.Id,
                ChronicDisease = disease,
                DiagnosedDate = _clock.UtcNow.Date,
                IsActive = true
            });
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _customers.GetWithConditionsAsync(customer.Id, cancellationToken);

        return saved!.ToDto();
    }
}
