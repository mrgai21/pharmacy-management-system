using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Settings;

namespace Pharmacy.Application.Features.Settings.Commands.UpdateSettings;

/// <summary>
/// Saves the pharmacy's details and its two windows. The administrator owns these: they decide what
/// prints on every receipt and how long a patient may bring a sale back.
/// </summary>
public sealed record UpdateSettingsCommand(
    string PharmacyName,
    string? PharmacyPhone,
    string? PharmacyAddress,
    string? ReceiptFooter,
    int ReturnWindowDays,
    int ExpiryAlertDays) : ICommand<SettingsDto>;
