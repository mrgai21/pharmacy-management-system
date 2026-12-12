using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.ReferenceData;

namespace Pharmacy.Api.Controllers;

/// <summary>The fixed lists (categories, units, roles, ...) with their Arabic labels.</summary>
[Route("api/reference-data")]
public sealed class ReferenceDataController : ApiControllerBase
{
    private readonly IQueryHandler<GetItemReferenceDataQuery, ItemReferenceDataDto> _getReferenceData;

    public ReferenceDataController(IQueryHandler<GetItemReferenceDataQuery, ItemReferenceDataDto> getReferenceData) =>
        _getReferenceData = getReferenceData;

    [HttpGet("items")]
    [ProducesResponseType<ItemReferenceDataDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetItemReferenceData(CancellationToken cancellationToken) =>
        FromResult(await _getReferenceData.HandleAsync(new GetItemReferenceDataQuery(), cancellationToken));
}
