using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Customers.Queries.GetCustomer;

public sealed record GetCustomerQuery(int Id) : IQuery<CustomerDto>;
