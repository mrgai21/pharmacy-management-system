using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Settings;
using Pharmacy.Application.Features.Settings.Commands.UpdateSettings;
using Pharmacy.Application.Features.Settings.Queries.GetSettings;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// The pharmacy's own configuration (FR-CFG-01, FR-CFG-02). Only an administrator may change it: the
/// name prints on every receipt and the return window is a promise to every patient.
/// </summary>
[Route("api/settings")]
public sealed class SettingsController : ApiControllerBase
{
    private readonly ISender _sender;

    public SettingsController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<SettingsDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetSettingsQuery(), cancellationToken));

    [HttpPut]
    [Authorize(Policy = "perm:settings.manage")]
    [ProducesResponseType<SettingsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        [FromBody] UpdateSettingsRequest request,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(
            new UpdateSettingsCommand(
                request.PharmacyName,
                request.PharmacyPhone,
                request.PharmacyAddress,
                request.ReceiptFooter,
                request.ReturnWindowDays,
                request.ExpiryAlertDays),
            cancellationToken));
}
