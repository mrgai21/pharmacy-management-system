using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Inventory.Alerts;
using Pharmacy.Application.Features.Inventory.Commands.AddStock;
using Pharmacy.Application.Features.Inventory.Commands.ReconcileStock;
using Pharmacy.Application.Features.Inventory.Queries.GetStockAdjustments;
using Pharmacy.Application.Features.Inventory.Queries.GetStock;

namespace Pharmacy.Api.Controllers;

/// <summary>Stock across items and branches, batch by batch.</summary>
[Route("api/inventory")]
public sealed class InventoryController : ApiControllerBase
{
    private readonly ISender _sender;

    public InventoryController(ISender sender) => _sender = sender;

    /// <summary>Stock batches, filterable by item and branch.</summary>
    [HttpGet("stock")]
    [ProducesResponseType<PagedResult<StockBatchDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStock(
        [FromQuery] int? itemId,
        [FromQuery] int? branchId,
        [FromQuery] bool includeExpired = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(
            new GetStockQuery(itemId, branchId, includeExpired, page, pageSize),
            cancellationToken));

    [HttpGet("alerts")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    public async Task<IActionResult> Alerts([FromQuery] bool unreadOnly = false, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        FromResult(await _sender.SendAsync(new GetInventoryAlertsQuery(unreadOnly, page, pageSize), ct));

    [HttpPut("alerts/{id:int}/read")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    public async Task<IActionResult> MarkAlertRead(int id, CancellationToken ct) =>
        FromResult(await _sender.SendAsync(new MarkInventoryAlertReadCommand(id), ct));

    [HttpGet("reorder-suggestions")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    public async Task<IActionResult> ReorderSuggestions(CancellationToken ct) =>
        FromResult(await _sender.SendAsync(new GetReorderSuggestionsQuery(), ct));

    [HttpPost("stock/{stockId:int}/adjustments")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    public async Task<IActionResult> Reconcile(int stockId, ReconcileStockRequest request, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new ReconcileStockCommand(stockId, request.ExpectedQuantity, request.CountedQuantity, request.Reason), cancellationToken), StatusCodes.Status201Created);

    [HttpGet("stock/{stockId:int}/adjustments")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    public async Task<IActionResult> Adjustments(int stockId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetStockAdjustmentsQuery(stockId, page, pageSize), cancellationToken));

    /// <summary>Records an opening or adjusted stock batch, in the item's base unit.</summary>
    [HttpPost("stock")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    [ProducesResponseType<StockBatchDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddStock(
        [FromBody] AddStockCommand command,
        CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(command, cancellationToken),
            StatusCodes.Status201Created);
}
