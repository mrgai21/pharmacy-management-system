using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Purchases.Queries.GetPurchase;

public sealed class GetPurchaseQueryHandler : IQueryHandler<GetPurchaseQuery, PurchaseDto>
{
    private readonly IPurchaseRepository _purchases;

    public GetPurchaseQueryHandler(IPurchaseRepository purchases) => _purchases = purchases;

    public async Task<Result<PurchaseDto>> HandleAsync(GetPurchaseQuery query, CancellationToken cancellationToken)
    {
        var invoice = await _purchases.GetByIdAsync(query.Id, cancellationToken);

        return invoice is null
            ? Error.NotFound("لا توجد فاتورة مشتريات بهذا الرقم.")
            : invoice.ToDto();
    }
}
