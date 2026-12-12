using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Customers;

namespace Pharmacy.Application.Features.Customers.Queries.GetCustomerAccount;

/// <summary>A patient's statement: the balance now, and the lines of the period asked for.</summary>
public sealed record GetCustomerAccountQuery(int CustomerId, DateTime? From, DateTime? To)
    : IQuery<CustomerAccountDto>;
