using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Returns.Queries.GetGeneralReturn;

public sealed class GetGeneralReturnQueryHandler : IQueryHandler<GetGeneralReturnQuery, GeneralReturnDto>
{
    private readonly IReturnRepository _returns;

    public GetGeneralReturnQueryHandler(IReturnRepository returns) => _returns = returns;

    public async Task<Result<GeneralReturnDto>> HandleAsync(
        GetGeneralReturnQuery query,
        CancellationToken cancellationToken)
    {
        var generalReturn = await _returns.GetGeneralReturnAsync(query.Id, cancellationToken);

        return generalReturn is null
            ? Error.NotFound("لا يوجد مرتجع عام بهذا الرقم.")
            : generalReturn.ToDto();
    }
}
