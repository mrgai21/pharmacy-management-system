using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Suppliers.Queries.GetSuppliers;

namespace Pharmacy.Api.Controllers;

/// <summary>The suppliers the pharmacy buys from.</summary>
[Route("api/suppliers")]
[Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
public sealed class SuppliersController : ApiControllerBase
{
    private readonly ISender _sender;

    public SuppliersController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SupplierDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetSuppliersQuery(), cancellationToken));
}
