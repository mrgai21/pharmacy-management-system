using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.TradeIns.Queries.GetTradeIn;

public sealed class GetTradeInQueryHandler : IQueryHandler<GetTradeInQuery, TradeInDto>
{
    private readonly ITradeInRepository _tradeIns;

    public GetTradeInQueryHandler(ITradeInRepository tradeIns) => _tradeIns = tradeIns;

    public async Task<Result<TradeInDto>> HandleAsync(GetTradeInQuery query, CancellationToken cancellationToken)
    {
        var tradeIn = await _tradeIns.GetByIdAsync(query.Id, cancellationToken);

        return tradeIn is null
            ? Error.NotFound("لا توجد عملية استبدال بهذا الرقم.")
            : tradeIn.ToDto();
    }
}
