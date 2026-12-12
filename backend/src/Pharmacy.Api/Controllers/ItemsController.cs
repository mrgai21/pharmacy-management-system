using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Inventory;
using Pharmacy.Application.Features.Inventory.GetStock;
using Pharmacy.Application.Features.Items;
using Pharmacy.Application.Features.Items.CreateItem;
using Pharmacy.Application.Features.Items.GetItem;
using Pharmacy.Application.Features.Items.GetItems;
using Pharmacy.Application.Features.Items.UpdateItem;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Api.Controllers;

/// <summary>Items: list, search, read, create, update, and the stock batches of one item.</summary>
[Route("api/items")]
public sealed class ItemsController : ApiControllerBase
{
    private readonly IQueryHandler<GetItemsQuery, PagedResult<ItemSummaryDto>> _getItems;
    private readonly IQueryHandler<GetItemQuery, ItemDetailDto> _getItem;
    private readonly ICommandHandler<CreateItemCommand, ItemDetailDto> _createItem;
    private readonly ICommandHandler<UpdateItemCommand, ItemDetailDto> _updateItem;
    private readonly IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>> _getStock;

    public ItemsController(
        IQueryHandler<GetItemsQuery, PagedResult<ItemSummaryDto>> getItems,
        IQueryHandler<GetItemQuery, ItemDetailDto> getItem,
        ICommandHandler<CreateItemCommand, ItemDetailDto> createItem,
        ICommandHandler<UpdateItemCommand, ItemDetailDto> updateItem,
        IQueryHandler<GetStockQuery, PagedResult<StockBatchDto>> getStock)
    {
        _getItems = getItems;
        _getItem = getItem;
        _createItem = createItem;
        _updateItem = updateItem;
        _getStock = getStock;
    }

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
        FromResult(await _getItems.HandleAsync(
            new GetItemsQuery(search, category, subCategory, includeSuspended, page, pageSize),
            cancellationToken));

    /// <summary>One item with its units, classification, company and active ingredients.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ItemDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetItem(int id, CancellationToken cancellationToken) =>
        FromResult(await _getItem.HandleAsync(new GetItemQuery(id), cancellationToken));

    /// <summary>Creates an item. The system assigns the item code.</summary>
    [HttpPost]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [ProducesResponseType<ItemDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateItem([FromBody] ItemInput input, CancellationToken cancellationToken) =>
        FromResult(
            await _createItem.HandleAsync(new CreateItemCommand(input), cancellationToken),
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
        FromResult(await _updateItem.HandleAsync(new UpdateItemCommand(id, input), cancellationToken));

    /// <summary>Stock batches of one item, nearest expiry first. Expired batches are hidden unless asked for.</summary>
    [HttpGet("{id:int}/stock")]
    [ProducesResponseType<PagedResult<StockBatchDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetItemStock(
        int id,
        [FromQuery] bool includeExpired = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        FromResult(await _getStock.HandleAsync(
            new GetStockQuery(id, null, includeExpired, page, pageSize),
            cancellationToken));
}
