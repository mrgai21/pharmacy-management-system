using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.Features.Settings;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Application.Features.Reports.Queries.GetStockReport;

public sealed class GetStockReportQueryHandler : IQueryHandler<GetStockReportQuery, StockReportDto>
{
    private readonly IReportRepository _reports;
    private readonly IReferenceDataRepository _referenceData;
    private readonly IDateTimeProvider _clock;

    public GetStockReportQueryHandler(
        IReportRepository reports,
        IReferenceDataRepository referenceData,
        IDateTimeProvider clock)
    {
        _reports = reports;
        _referenceData = referenceData;
        _clock = clock;
    }

    public async Task<Result<StockReportDto>> HandleAsync(
        GetStockReportQuery query,
        CancellationToken cancellationToken)
    {
        var today = _clock.UtcNow.Date;

        // The administrator decides how far ahead the expiry alert looks, so the number on the screen
        // and the number the pharmacy works to are the same one.
        var alertDays = SettingsPolicy.ExpiryDays(
            await _referenceData.GetSettingAsync(SettingsPolicy.ExpiryAlertDays, cancellationToken));

        var stock = await _reports.GetStockAsync(today, today.AddDays(alertDays), cancellationToken);
        var byCategory = await _reports.GetStockByCategoryAsync(cancellationToken);

        return new StockReportDto(
            stock.ItemsCount,
            stock.BatchesCount,
            stock.StockValue,
            stock.LowStockCount,
            stock.ExpiringSoonCount,
            alertDays,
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
