using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Settings;

namespace Pharmacy.Application.Features.Settings.Queries.GetSettings;

public sealed class GetSettingsQueryHandler : IQueryHandler<GetSettingsQuery, SettingsDto>
{
    private readonly ISettingsRepository _settings;

    public GetSettingsQueryHandler(ISettingsRepository settings) => _settings = settings;

    public async Task<Result<SettingsDto>> HandleAsync(GetSettingsQuery query, CancellationToken cancellationToken)
    {
        var values = await _settings.GetAllAsync(cancellationToken);

        return new SettingsDto(
            values.GetValueOrDefault(SettingsPolicy.PharmacyName) ?? "صيدلية",
            values.GetValueOrDefault(SettingsPolicy.PharmacyPhone),
            values.GetValueOrDefault(SettingsPolicy.PharmacyAddress),
            values.GetValueOrDefault(SettingsPolicy.ReceiptFooter),
            SettingsPolicy.Days(values.GetValueOrDefault(SettingsPolicy.ReturnWindowDays), 0),
            SettingsPolicy.ExpiryDays(values.GetValueOrDefault(SettingsPolicy.ExpiryAlertDays)));
    }
}
