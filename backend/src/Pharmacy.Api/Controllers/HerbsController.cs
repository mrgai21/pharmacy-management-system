using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Herbs.Queries.GetHerb;
using Pharmacy.Application.Features.Herbs.Queries.SearchHerbs;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// The herbal reference: search by disease or by active ingredient, and read the monograph (FR-9).
/// The content is reference material for the pharmacist, not a prescription.
/// </summary>
[Route("api/herbs")]
[Authorize]
public sealed class HerbsController : ApiControllerBase
{
    private readonly ISender _sender;

    public HerbsController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<HerbSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new SearchHerbsQuery(q), cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<HerbDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetHerbQuery(id), cancellationToken));
}
