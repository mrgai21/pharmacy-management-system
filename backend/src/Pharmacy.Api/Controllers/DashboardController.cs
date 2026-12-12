using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Dashboard.Queries.GetDashboard;

namespace Pharmacy.Api.Controllers;

/// <summary>The home screen: today's takings, stock warnings, the week's sales and the newest invoices.</summary>
[Route("api/dashboard")]
[Authorize(Roles = "Administrator,Pharmacist,Cashier,Supervisor")]
public sealed class DashboardController : ApiControllerBase
{
    private readonly ISender _sender;

    public DashboardController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<DashboardDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetDashboardQuery(), cancellationToken));
}
