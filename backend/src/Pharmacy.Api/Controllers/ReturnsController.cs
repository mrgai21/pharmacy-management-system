using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Returns.Commands.CreateGeneralReturn;
using Pharmacy.Application.Features.Returns.Commands.CreateSalesReturn;
using Pharmacy.Application.Features.Returns.Queries.GetGeneralReturn;
using Pharmacy.Application.Features.Returns.Queries.GetGeneralReturns;
using Pharmacy.Application.Features.Returns.Queries.GetSalesReturn;
using Pharmacy.Application.Features.Returns.Queries.GetSalesReturns;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// Returns: items coming back against an invoice, and items taken back without one. Both record what
/// went back on the shelf and what left the cash drawer.
/// </summary>
[Route("api/returns")]
[Authorize(Roles = "Administrator,Pharmacist,Supervisor,Cashier")]
public sealed class ReturnsController : ApiControllerBase
{
    private readonly ISender _sender;

    public ReturnsController(ISender sender) => _sender = sender;

    [HttpGet("sales")]
    [ProducesResponseType<PagedResult<SalesReturnSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListSalesReturns(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetSalesReturnsQuery(search, page, pageSize), cancellationToken));

    [HttpGet("sales/{id:int}")]
    [ProducesResponseType<SalesReturnDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSalesReturn(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetSalesReturnQuery(id), cancellationToken));

    [HttpPost("sales")]
    [Authorize(Roles = "Administrator,Pharmacist,Cashier")]
    [ProducesResponseType<SalesReturnDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSalesReturn(
        [FromBody] CreateSalesReturnCommand command,
        CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(command, cancellationToken),
            StatusCodes.Status201Created);

    [HttpGet("general")]
    [ProducesResponseType<PagedResult<GeneralReturnSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListGeneralReturns(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetGeneralReturnsQuery(search, page, pageSize), cancellationToken));

    [HttpGet("general/{id:int}")]
    [ProducesResponseType<GeneralReturnDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetGeneralReturn(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetGeneralReturnQuery(id), cancellationToken));

    [HttpPost("general")]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [ProducesResponseType<GeneralReturnDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateGeneralReturn(
        [FromBody] CreateGeneralReturnCommand command,
        CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(command, cancellationToken),
            StatusCodes.Status201Created);
}
