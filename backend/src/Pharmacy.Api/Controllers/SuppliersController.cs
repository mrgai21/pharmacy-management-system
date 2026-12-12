using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Suppliers.Queries.GetSuppliers;
using Pharmacy.Application.Features.Suppliers.Queries.FindSuppliers;
using Pharmacy.Application.Features.Suppliers.Commands.SaveSupplier;

namespace Pharmacy.Api.Controllers;

/// <summary>The suppliers the pharmacy buys from.</summary>
[Route("api/suppliers")]
[Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
public sealed class SuppliersController : ApiControllerBase
{
    private readonly ISender _sender;

    public SuppliersController(ISender sender) => _sender = sender;

    [HttpGet("records")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Records(string? search, int page = 1, int pageSize = 20, CancellationToken ct = default) =>
        FromResult(await _sender.SendAsync(new FindSuppliersQuery(search, page, pageSize), ct));

    [HttpPost]
    [Authorize(Policy = "perm:purchases.create")]
    public async Task<IActionResult> Create(SaveSupplierRequest request, CancellationToken ct) =>
        FromResult(await _sender.SendAsync(new SaveSupplierCommand(null, request), ct), StatusCodes.Status201Created);

    [HttpPut("{id:int}")]
    [Authorize(Policy = "perm:purchases.create")]
    public async Task<IActionResult> Update(int id, SaveSupplierRequest request, CancellationToken ct) =>
        FromResult(await _sender.SendAsync(new SaveSupplierCommand(id, request), ct));

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SupplierDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetSuppliersQuery(), cancellationToken));
}
