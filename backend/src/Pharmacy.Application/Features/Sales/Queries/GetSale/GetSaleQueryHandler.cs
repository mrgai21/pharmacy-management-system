using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Sales.Queries.GetSale;

public sealed class GetSaleQueryHandler : IQueryHandler<GetSaleQuery, SaleDto>
{
    private readonly ISalesRepository _sales;
    private readonly ISettingsRepository _settings;

    public GetSaleQueryHandler(ISalesRepository sales, ISettingsRepository settings)
    {
        _sales = sales;
        _settings = settings;
    }

    public async Task<Result<SaleDto>> HandleAsync(GetSaleQuery query, CancellationToken cancellationToken)
    {
        var invoice = await _sales.GetByIdAsync(query.Id, cancellationToken);

        if (invoice is null)
        {
            return Error.NotFound($"لا توجد فاتورة بيع بالرقم {query.Id}.");
        }

        var details = await _settings.GetAllAsync(cancellationToken);

        return invoice.ToDto(settings: details);
    }
}
