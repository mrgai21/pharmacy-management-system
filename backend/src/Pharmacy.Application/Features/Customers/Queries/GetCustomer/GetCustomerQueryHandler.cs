using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Customers.Queries.GetCustomer;

public sealed class GetCustomerQueryHandler : IQueryHandler<GetCustomerQuery, CustomerDto>
{
    private readonly ICustomerRepository _customers;

    public GetCustomerQueryHandler(ICustomerRepository customers) => _customers = customers;

    public async Task<Result<CustomerDto>> HandleAsync(GetCustomerQuery query, CancellationToken cancellationToken)
    {
        var customer = await _customers.GetWithConditionsAsync(query.Id, cancellationToken);

        return customer is null
            ? Error.NotFound($"لا يوجد عميل بالرقم {query.Id}.")
            : customer.ToDto();
    }
}
