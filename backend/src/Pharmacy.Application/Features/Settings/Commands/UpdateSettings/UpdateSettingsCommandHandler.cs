using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Application.DTOs.Settings;
using Pharmacy.Application.Features.Settings.Queries.GetSettings;

namespace Pharmacy.Application.Features.Settings.Commands.UpdateSettings;

public sealed class UpdateSettingsCommandHandler : ICommandHandler<UpdateSettingsCommand, SettingsDto>
{
    private readonly ISettingsRepository _settings;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISender _sender;

    public UpdateSettingsCommandHandler(ISettingsRepository settings, IUnitOfWork unitOfWork, ISender sender)
    {
        _settings = settings;
        _unitOfWork = unitOfWork;
        _sender = sender;
    }

    public async Task<Result<SettingsDto>> HandleAsync(
        UpdateSettingsCommand command,
        CancellationToken cancellationToken)
    {
        var name = command.PharmacyName?.Trim();
        var phone = string.IsNullOrWhiteSpace(command.PharmacyPhone) ? null : command.PharmacyPhone.Trim();
        var address = string.IsNullOrWhiteSpace(command.PharmacyAddress) ? null : command.PharmacyAddress.Trim();
        var footer = string.IsNullOrWhiteSpace(command.ReceiptFooter) ? null : command.ReceiptFooter.Trim();

        var errors = SettingsPolicy.Validate(name, phone, address, footer, command.ReturnWindowDays, command.ExpiryAlertDays);

        if (errors.Count > 0)
        {
            return Error.Validation(errors);
        }

        await _settings.SetAsync(SettingsPolicy.PharmacyName, name, cancellationToken);
        await _settings.SetAsync(SettingsPolicy.PharmacyPhone, phone, cancellationToken);
        await _settings.SetAsync(SettingsPolicy.PharmacyAddress, address, cancellationToken);
        await _settings.SetAsync(SettingsPolicy.ReceiptFooter, footer, cancellationToken);
        await _settings.SetAsync(SettingsPolicy.ReturnWindowDays, command.ReturnWindowDays.ToString(), cancellationToken);
        await _settings.SetAsync(SettingsPolicy.ExpiryAlertDays, command.ExpiryAlertDays.ToString(), cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await _sender.SendAsync(new GetSettingsQuery(), cancellationToken);
    }
}
