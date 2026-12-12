using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Purchases.Commands.CreatePurchase;
using Pharmacy.Application.Features.Purchases.Commands.PostPurchase;
using Pharmacy.Application.Features.Purchases.Commands.DeletePurchaseDraft;
using Pharmacy.Application.Features.Purchases.Commands.UpdatePurchasePrices;
using Pharmacy.Application.Features.Purchases.Queries.GetPurchase;
using Pharmacy.Application.Features.Purchases.Queries.GetPurchases;

namespace Pharmacy.Api.Controllers;

/// <summary>Supplier invoices and the stock batches they bring in.</summary>
[Route("api/purchases")]
[Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
public sealed class PurchasesController : ApiControllerBase
{
    private readonly ISender _sender;

    public PurchasesController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<PagedResult<PurchaseSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] string? search,
        [FromQuery] int? supplierId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetPurchasesQuery(search, page, pageSize, supplierId), cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<PurchaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetPurchaseQuery(id), cancellationToken));

    [HttpPost]
    [Authorize(Policy = "perm:purchases.create")]
    [ProducesResponseType<PurchaseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseCommand command,
        CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(command, cancellationToken),
            StatusCodes.Status201Created);

    /// <summary>Changes the selling price on the invoice's lines, so the counter charges the new price.</summary>
    /// <summary>Posts a draft invoice: its lines reach stock and it becomes history.</summary>
    [HttpPost("{id:int}/post")]
    [Authorize(Policy = "perm:purchases.create")]
    [ProducesResponseType<PurchaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new PostPurchaseCommand(id), cancellationToken));

    /// <summary>Throws away a draft invoice. Completed invoices are never deleted.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = "perm:purchases.create")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteDraft(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.SendAsync(new DeletePurchaseDraftCommand(id), cancellationToken);

        return result.IsSuccess ? NoContent() : ProblemResponse(result.Error!);
    }

    [HttpPut("{id:int}/prices")]
    [Authorize(Policy = "perm:purchases.create")]
    [ProducesResponseType<PurchaseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdatePrices(
        int id,
        [FromBody] UpdatePricesRequest request,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(
            new UpdatePurchasePricesCommand(id, request.Lines),
            cancellationToken));
}

/// <summary>The body of a price edit: the lines whose selling price changed.</summary>
public sealed record UpdatePricesRequest(IReadOnlyList<UpdatePriceLineInput> Lines);
