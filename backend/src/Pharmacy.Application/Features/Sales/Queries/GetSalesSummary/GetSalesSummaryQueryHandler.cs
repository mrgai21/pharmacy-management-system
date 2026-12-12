using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Sales.Queries.GetSalesSummary;

public sealed class GetSalesSummaryQueryHandler : IQueryHandler<GetSalesSummaryQuery, SalesSummaryDto>
{
    private readonly ISalesRepository _sales;

    public GetSalesSummaryQueryHandler(ISalesRepository sales) => _sales = sales;

    public async Task<Result<SalesSummaryDto>> HandleAsync(
        GetSalesSummaryQuery query,
        CancellationToken cancellationToken)
    {
        var totals = await _sales.GetSummaryAsync(
            query.From,
            query.To,
            query.PaymentType,
            string.IsNullOrWhiteSpace(query.Search) ? null : query.Search.Trim(),
            cancellationToken);

        return new SalesSummaryDto(totals.SalesCount, totals.TotalAmount, totals.AverageSale);
    }
}
