using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Shifts;
using Pharmacy.Application.Features.Shifts.CloseShift;
using Pharmacy.Application.Features.Shifts.GetCurrentShift;
using Pharmacy.Application.Features.Shifts.OpenShift;

namespace Pharmacy.Api.Controllers;

/// <summary>Register shifts: opening the drawer and closing it against a cash count.</summary>
[Route("api/shifts")]
[Authorize(Roles = "Administrator,Pharmacist,Cashier,Supervisor")]
public sealed class ShiftsController : ApiControllerBase
{
    private readonly ICommandHandler<OpenShiftCommand, ShiftDto> _open;
    private readonly ICommandHandler<CloseShiftCommand, ShiftSummaryDto> _close;
    private readonly IQueryHandler<GetCurrentShiftQuery, ShiftDto?> _current;

    public ShiftsController(
        ICommandHandler<OpenShiftCommand, ShiftDto> open,
        ICommandHandler<CloseShiftCommand, ShiftSummaryDto> close,
        IQueryHandler<GetCurrentShiftQuery, ShiftDto?> current)
    {
        _open = open;
        _close = close;
        _current = current;
    }

    /// <summary>The caller's open shift, or 204 when they have not opened one.</summary>
    [HttpGet("current")]
    [ProducesResponseType<ShiftDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> GetCurrent(CancellationToken cancellationToken)
    {
        var result = await _current.HandleAsync(new GetCurrentShiftQuery(), cancellationToken);

        if (result.IsFailure)
        {
            return ProblemResponse(result.Error!);
        }

        return result.Value is null ? NoContent() : Ok(result.Value);
    }

    /// <summary>Opens a shift with the float counted in the drawer.</summary>
    [HttpPost("open")]
    [ProducesResponseType<ShiftDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Open([FromBody] OpenShiftRequest request, CancellationToken cancellationToken) =>
        FromResult(
            await _open.HandleAsync(new OpenShiftCommand(request.OpeningCash), cancellationToken),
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
        FromResult(await _close.HandleAsync(new CloseShiftCommand(id, request.CountedCash), cancellationToken));

    public sealed record OpenShiftRequest(decimal OpeningCash);

    public sealed record CloseShiftRequest(decimal CountedCash);
}
