using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Suppliers.Queries.GetSuppliers;
using Pharmacy.Application.Features.Suppliers.Queries.FindSuppliers;
using Pharmacy.Application.Features.Suppliers.Commands.RecordSupplierPayment;
using Pharmacy.Application.Features.Suppliers.Commands.SaveSupplier;
using Pharmacy.Application.Features.Suppliers.Queries.GetSupplierBalances;
using Pharmacy.Application.Features.Suppliers.Queries.GetSupplierPayments;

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

    /// <summary>What the pharmacy owes each supplier: completed invoices less payments.</summary>
    [HttpGet("balances")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType<IReadOnlyList<SupplierBalanceDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Balances(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetSupplierBalancesQuery(), cancellationToken));

    [HttpGet("{id:int}/payments")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType<IReadOnlyList<SupplierPaymentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Payments(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetSupplierPaymentsQuery(id), cancellationToken));

    /// <summary>Records a payment to a supplier and answers with the balance it leaves.</summary>
    [HttpPost("{id:int}/payments")]
    [Authorize(Policy = "perm:purchases.create")]
    [ProducesResponseType<SupplierBalanceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RecordPayment(
        int id,
        RecordSupplierPaymentRequest request,
        CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(
                new RecordSupplierPaymentCommand(id, request.Amount, request.Date, request.Method, request.Reference, request.Notes),
                cancellationToken),
            StatusCodes.Status201Created);

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SupplierDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetSuppliersQuery(), cancellationToken));
}
