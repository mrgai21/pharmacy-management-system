using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Customers;
using Pharmacy.Application.Mappings;

namespace Pharmacy.Application.Features.Customers.Queries.GetCustomer;

public sealed class GetCustomerQueryHandler : IQueryHandler<GetCustomerQuery, CustomerDto>
{
    private readonly ICustomerRepository _customers;
    private readonly ICustomerCreditRepository _credit;

    public GetCustomerQueryHandler(ICustomerRepository customers, ICustomerCreditRepository credit)
    {
        _customers = customers;
        _credit = credit;
    }

    public async Task<Result<CustomerDto>> HandleAsync(GetCustomerQuery query, CancellationToken cancellationToken)
    {
        var customer = await _customers.GetWithConditionsAsync(query.Id, cancellationToken);

        if (customer is null)
        {
            return Error.NotFound($"لا يوجد عميل بالرقم {query.Id}.");
        }

        var balance = await _credit.GetBalanceAsync(customer.Id, cancellationToken);

        return customer.ToDto(balance);
    }
}
