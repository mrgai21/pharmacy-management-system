using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Customers;

namespace Pharmacy.Application.Features.Customers.Commands.AdjustCustomerAccount;

/// <summary>
/// A correction an administrator makes to a patient's account: a positive amount adds to what is owed
/// (a charge that was never invoiced), a negative one takes it off (a discount, or an old debt written off).
/// </summary>
public sealed record AdjustCustomerAccountCommand(
    int CustomerId,
    decimal Amount,
    string Note) : ICommand<CustomerAccountDto>;
