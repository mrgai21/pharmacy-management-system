using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Sales.Queries.GetSale;

public sealed class GetSaleQueryHandler : IQueryHandler<GetSaleQuery, SaleDto>
{
    private readonly ISalesRepository _sales;
    private readonly IReferenceDataRepository _referenceData;

    public GetSaleQueryHandler(ISalesRepository sales, IReferenceDataRepository referenceData)
    {
        _sales = sales;
        _referenceData = referenceData;
    }

    public async Task<Result<SaleDto>> HandleAsync(GetSaleQuery query, CancellationToken cancellationToken)
    {
        var invoice = await _sales.GetByIdAsync(query.Id, cancellationToken);

        if (invoice is null)
        {
            return Error.NotFound($"لا توجد فاتورة بيع بالرقم {query.Id}.");
        }

        var pharmacyName = await _referenceData.GetSettingAsync("pharmacy.name", cancellationToken) ?? "صيدلية";

        return invoice.ToDto(pharmacyName: pharmacyName);
    }
}
