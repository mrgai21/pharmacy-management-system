using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Customers.Commands.SetChronicDiseases;

public sealed class SetCustomerChronicDiseasesCommandHandler
    : ICommandHandler<SetCustomerChronicDiseasesCommand, CustomerDto>
{
    private readonly ICustomerRepository _customers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _clock;

    public SetCustomerChronicDiseasesCommandHandler(
        ICustomerRepository customers,
        IUnitOfWork unitOfWork,
        IDateTimeProvider clock)
    {
        _customers = customers;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<Result<CustomerDto>> HandleAsync(
        SetCustomerChronicDiseasesCommand command,
        CancellationToken cancellationToken)
    {
        var customer = await _customers.GetWithConditionsAsync(command.CustomerId, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound($"لا يوجد عميل بالرقم {command.CustomerId}.");
        }

        var unknown = command.Diseases.Where(disease => !Enum.IsDefined(disease)).Distinct().ToList();

        if (unknown.Count > 0)
        {
            return Error.Validation("diseases", $"أمراض غير معروفة: {string.Join(", ", unknown)}.");
        }

        var wanted = command.Diseases.Distinct().ToList();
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
