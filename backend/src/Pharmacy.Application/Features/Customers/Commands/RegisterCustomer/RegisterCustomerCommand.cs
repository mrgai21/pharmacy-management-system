using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;
using Pharmacy.Domain.Services;

namespace Pharmacy.Application.Features.Customers.Commands.RegisterCustomer;

/// <summary>
/// Registers a patient at the counter. The pharmacist records the demographics and ticks the chronic
/// diseases the patient has; the patient never fills this in themselves.
/// </summary>
public sealed record RegisterCustomerCommand(
    string FullName,
    string? Phone,
    string? Phone2,
    string? Address,
    IReadOnlyList<ChronicDisease> ChronicDiseases,
    decimal CreditLimit = CustomerCreditPolicy.DefaultCreditLimit) : ICommand<CustomerDto>;
