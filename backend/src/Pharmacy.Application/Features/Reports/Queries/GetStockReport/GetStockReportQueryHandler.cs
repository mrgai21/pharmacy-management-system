using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Reports.Queries.GetStockReport;

public sealed class GetStockReportQueryHandler : IQueryHandler<GetStockReportQuery, StockReportDto>
{
    private readonly IReportRepository _reports;
    private readonly IDateTimeProvider _clock;

    public GetStockReportQueryHandler(IReportRepository reports, IDateTimeProvider clock)
    {
        _reports = reports;
        _clock = clock;
    }

    public async Task<Result<StockReportDto>> HandleAsync(
        GetStockReportQuery query,
        CancellationToken cancellationToken)
    {
        var today = _clock.UtcNow.Date;

        var stock = await _reports.GetStockAsync(today, today.AddDays(90), cancellationToken);
        var byCategory = await _reports.GetStockByCategoryAsync(cancellationToken);

        return new StockReportDto(
            stock.ItemsCount,
            stock.BatchesCount,
            stock.StockValue,
            stock.LowStockCount,
            stock.ExpiringSoonCount,
            stock.ExpiredCount,
            stock.ExpiredValue,
            byCategory
                .Select(row => new StockCategoryDto(
                    Enum.TryParse<ItemCategory>(row.Category, out var category)
                        ? category.ToArabic()
                        : row.Category,
                    row.Quantity,
                    row.Value))
                .OrderByDescending(row => row.Value)
                .ToList());
    }
}
