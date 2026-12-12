using Pharmacy.Application.Common.Messaging;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Customers.Commands.UpdateCustomer;

/// <summary>
/// Edits a patient's details and the chronic diseases on their record. The pharmacist fills this in;
/// diseases that stay keep the diagnosis date already recorded for them.
/// </summary>
public sealed record UpdateCustomerCommand(
    int CustomerId,
    string FullName,
    string? Phone,
    string? Phone2,
    string? Address,
    bool IsActive,
    IReadOnlyList<ChronicDisease> ChronicDiseases,
    decimal CreditLimit) : ICommand<CustomerDto>;
