using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Customers.Commands.RecordCustomerPayment;

/// <summary>
/// A patient pays part or all of what their account owes. Cash goes into the open drawer of the
/// employee who took it; a card payment does not touch the drawer.
/// </summary>
public sealed record RecordCustomerPaymentCommand(
    int CustomerId,
    decimal Amount,
    PaymentType Method,
    string? Note) : ICommand<CustomerAccountDto>;
