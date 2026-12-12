using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Customers.Commands.RegisterCustomer;

public sealed class RegisterCustomerCommandHandler
    : ICommandHandler<RegisterCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public RegisterCustomerCommandHandler(
        ICustomerRepository customers,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<CustomerDto>> HandleAsync(
        RegisterCustomerCommand command,
        CancellationToken cancellationToken)
    {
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

        var customer = new Customer
        {
            Code = await _customers.NextCodeAsync(cancellationToken),
            FullName = command.FullName.Trim(),
            Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim(),
            Phone2 = string.IsNullOrWhiteSpace(command.Phone2) ? null : command.Phone2.Trim(),
            Address = string.IsNullOrWhiteSpace(command.Address) ? null : command.Address.Trim(),
            IsActive = true,
            CreditLimit = decimal.Round(command.CreditLimit, 2)
        };

        foreach (var disease in command.ChronicDiseases.Distinct())
        {
            customer.Conditions.Add(new CustomerCondition
            {
                ChronicDisease = disease,
                DiagnosedDate = _clock.UtcNow.Date,
                IsActive = true
            });
        }

        _customers.Add(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _customers.GetWithConditionsAsync(customer.Id, cancellationToken);

        return saved!.ToDto();
    }
}
