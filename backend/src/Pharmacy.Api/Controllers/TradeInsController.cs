using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.TradeIns;
using Pharmacy.Application.Features.TradeIns.Commands.CreateTradeIn;
using Pharmacy.Application.Features.TradeIns.Queries.GetTradeIn;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// The counter exchange: a patient hands medicines over and takes others from the shelf in one step.
/// The incoming side goes into stock as batches, the outgoing side leaves through a sales invoice, and
/// both are written together.
/// </summary>
[Route("api/trade-ins")]
[Authorize(Roles = "Administrator,Pharmacist")]
public sealed class TradeInsController : ApiControllerBase
{
    private readonly ISender _sender;

    public TradeInsController(ISender sender) => _sender = sender;

    [HttpPost]
    [Authorize(Policy = "perm:sales.return")]
    [ProducesResponseType<TradeInDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateTradeInCommand command,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(command, cancellationToken), StatusCodes.Status201Created);

    [HttpGet("{id:int}")]
    [ProducesResponseType<TradeInDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetTradeInQuery(id), cancellationToken));
}
