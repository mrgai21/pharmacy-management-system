using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.ReferenceData.Queries.GetItemReferenceData;

namespace Pharmacy.Api.Controllers;

/// <summary>The fixed lists (categories, units, roles, ...) with their Arabic labels.</summary>
[Route("api/reference-data")]
public sealed class ReferenceDataController : ApiControllerBase
{
    private readonly ISender _sender;

    public ReferenceDataController(ISender sender) => _sender = sender;

    [HttpGet("items")]
    [ProducesResponseType<ItemReferenceDataDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetItemReferenceData(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetItemReferenceDataQuery(), cancellationToken));
}
