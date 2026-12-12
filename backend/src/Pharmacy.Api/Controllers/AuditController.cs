using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Audit.Queries.GetAuditEntries;

namespace Pharmacy.Api.Controllers;

/// <summary>The activity log: who did what, when, and on which record.</summary>
[Route("api/audit")]
[Authorize(Roles = "Administrator,Supervisor")]
public sealed class AuditController : ApiControllerBase
{
    private readonly ISender _sender;

    public AuditController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<PagedResult<AuditEntryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetAuditEntriesQuery(from, to, search, page, pageSize), cancellationToken));
}
