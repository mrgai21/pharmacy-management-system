using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Inventory;
using Pharmacy.Application.Features.Inventory.AddStock;
using Pharmacy.Application.Features.Inventory.GetStock;

namespace Pharmacy.Api.Controllers;

/// <summary>Stock across items and branches, batch by batch.</summary>
[Route("api/inventory")]
public sealed class InventoryController : ApiControllerBase
{
    private readonly IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>> _getStock;
    private readonly ICommandHandler<AddStockCommand, StockBatchDto> _addStock;

    public InventoryController(
        IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>> getStock,
        ICommandHandler<AddStockCommand, StockBatchDto> addStock)
    {
        _getStock = getStock;
        _addStock = addStock;
    }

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
        FromResult(await _getStock.HandleAsync(
            new GetStockQuery(itemId, branchId, includeExpired, page, pageSize),
            cancellationToken));

    /// <summary>Records an opening or adjusted stock batch, in the item's base unit.</summary>
    [HttpPost("stock")]
    [Authorize(Roles = "Administrator,Pharmacist,Supervisor")]
    [ProducesResponseType<StockBatchDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddStock(
        [FromBody] AddStockCommand command,
        CancellationToken cancellationToken) =>
        FromResult(
            await _addStock.HandleAsync(command, cancellationToken),
            StatusCodes.Status201Created);
}
