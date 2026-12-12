using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Returns.Queries.GetSalesReturn;

public sealed class GetSalesReturnQueryHandler : IQueryHandler<GetSalesReturnQuery, SalesReturnDto>
{
    private readonly IReturnRepository _returns;

    public GetSalesReturnQueryHandler(IReturnRepository returns) => _returns = returns;

    public async Task<Result<SalesReturnDto>> HandleAsync(GetSalesReturnQuery query, CancellationToken cancellationToken)
    {
        var salesReturn = await _returns.GetSalesReturnAsync(query.Id, cancellationToken);

        return salesReturn is null
            ? Error.NotFound("لا يوجد مرتجع بهذا الرقم.")
            : salesReturn.ToDto();
    }
}
