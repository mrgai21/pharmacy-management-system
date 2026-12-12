using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Items;
using Pharmacy.Application.Features.Items.Commands.CreateItem;
using Pharmacy.Application.Features.Items.Commands.UpdateItem;
using Pharmacy.Application.Features.Items.Queries.GetItem;
using Pharmacy.Application.Features.Items.Queries.GetItems;
using Pharmacy.Application.Features.Inventory.Queries.GetStock;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Api.Controllers;

/// <summary>Items: list, search, read, create, update, and the stock batches of one item.</summary>
[Route("api/items")]
public sealed class ItemsController : ApiControllerBase
{
    private readonly ISender _sender;

    public ItemsController(ISender sender) => _sender = sender;

    /// <summary>Paged item list; <paramref name="search"/> matches code, barcode and both names.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<ItemSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetItems(
        [FromQuery] string? search,
        [FromQuery] ItemCategory? category,
        [FromQuery] ItemSubCategory? subCategory,
        [FromQuery] bool includeSuspended = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(
            new GetItemsQuery(search, category, subCategory, includeSuspended, page, pageSize),
            cancellationToken));

    /// <summary>One item with its units, classification, company and active ingredients.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ItemDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetItem(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetItemQuery(id), cancellationToken));

    /// <summary>Creates an item. The system assigns the item code.</summary>
    [HttpPost]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [ProducesResponseType<ItemDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateItem([FromBody] ItemInput input, CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(new CreateItemCommand(input), cancellationToken),
            StatusCodes.Status201Created);

    /// <summary>Updates an item's editable fields. The code cannot be changed.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [ProducesResponseType<ItemDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateItem(
        int id,
        [FromBody] ItemInput input,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new UpdateItemCommand(id, input), cancellationToken));

    /// <summary>Stock batches of one item, nearest expiry first. Expired batches are hidden unless asked for.</summary>
    [HttpGet("{id:int}/stock")]
    [ProducesResponseType<PagedResult<StockBatchDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetItemStock(
        int id,
        [FromQuery] bool includeExpired = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(
            new GetStockQuery(id, null, includeExpired, page, pageSize),
            cancellationToken));
}
