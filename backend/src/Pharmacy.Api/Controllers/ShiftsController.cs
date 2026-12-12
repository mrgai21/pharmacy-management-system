using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Shifts.Commands.CloseShift;
using Pharmacy.Application.Features.Shifts.Commands.HandoverShift;
using Pharmacy.Application.Features.Shifts.Queries.GetShifts;
using Pharmacy.Application.Features.Shifts.Queries.GetShiftTotals;
using Pharmacy.Application.Features.Shifts.Queries.GetShiftReceivers;
using Pharmacy.Application.Features.Shifts.Commands.OpenShift;
using Pharmacy.Application.Features.Shifts.Queries.GetCurrentShift;

namespace Pharmacy.Api.Controllers;

/// <summary>Register shifts: opening the drawer and closing it against a cash count.</summary>
[Route("api/shifts")]
[Authorize(Roles = "Administrator,Pharmacist,Cashier,Supervisor")]
public sealed class ShiftsController : ApiControllerBase
{
    private readonly ISender _sender;

    public ShiftsController(ISender sender) => _sender = sender;

    /// <summary>The caller's open shift, or 204 when they have not opened one.</summary>
    [HttpGet("current")]
    [ProducesResponseType<ShiftDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetCurrent(CancellationToken cancellationToken)
    {
        var result = await _sender.SendAsync(new GetCurrentShiftQuery(), cancellationToken);

        if (result.IsFailure)
        {
            return ProblemResponse(result.Error!);
        }

        return result.Value is null ? NoContent() : Ok(result.Value);
    }

    /// <summary>Opens a shift with the float counted in the drawer.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<ShiftListItemDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetShiftsQuery(page, pageSize), cancellationToken));

    [HttpGet("{id:int}/totals")]
    [ProducesResponseType<ShiftTotalsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Totals(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetShiftTotalsQuery(id), cancellationToken));

    [HttpGet("receivers")]
    [ProducesResponseType<IReadOnlyList<ShiftReceiverDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Receivers(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetShiftReceiversQuery(), cancellationToken));

    /// <summary>Closes this shift with the counted drawer and opens the receiver's shift with that count.</summary>
    [HttpPost("{id:int}/handover")]
    [ProducesResponseType<ShiftHandoverDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Handover(
        int id,
        [FromBody] HandoverShiftRequest request,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(
            new HandoverShiftCommand(id, request.CountedCash, request.ToUserId),
            cancellationToken));

    [HttpPost("open")]
    [ProducesResponseType<ShiftDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Open([FromBody] OpenShiftRequest request, CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(new OpenShiftCommand(request.OpeningCash), cancellationToken),
            StatusCodes.Status201Created);

    /// <summary>Closes a shift against the cash counted in the drawer and returns the closing report.</summary>
    [HttpPost("{id:int}/close")]
    [ProducesResponseType<ShiftSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Close(
        int id,
        [FromBody] CloseShiftRequest request,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new CloseShiftCommand(id, request.CountedCash), cancellationToken));

    public sealed record OpenShiftRequest(decimal OpeningCash);

    public sealed record CloseShiftRequest(decimal CountedCash);
}
