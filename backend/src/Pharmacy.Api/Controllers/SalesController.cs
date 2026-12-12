using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Sales;
using Pharmacy.Application.Features.Sales.CreateSale;
using Pharmacy.Application.Features.Sales.GetSale;
using Pharmacy.Application.Features.Sales.GetSalePrice;
using Pharmacy.Application.Features.Sales.GetSales;
using Pharmacy.Application.Features.Sales.GetSalesSummary;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Api.Controllers;

/// <summary>Point of sale and sales history.</summary>
[Route("api/sales")]
[Authorize(Roles = "Administrator,Pharmacist,Cashier,Supervisor")]
public sealed class SalesController : ApiControllerBase
{
    private readonly ICommandHandler<CreateSaleCommand, SaleDto> _createSale;
    private readonly IQueryHandler<GetSalesQuery, PagedResult<SaleSummaryDto>> _getSales;
    private readonly IQueryHandler<GetSaleQuery, SaleDto> _getSale;
    private readonly IQueryHandler<GetSalePriceQuery, SalePriceDto> _getPrice;
    private readonly IQueryHandler<GetSalesSummaryQuery, SalesSummaryDto> _getSummary;

    public SalesController(
        ICommandHandler<CreateSaleCommand, SaleDto> createSale,
        IQueryHandler<GetSalesQuery, PagedResult<SaleSummaryDto>> getSales,
        IQueryHandler<GetSaleQuery, SaleDto> getSale,
        IQueryHandler<GetSalePriceQuery, SalePriceDto> getPrice,
        IQueryHandler<GetSalesSummaryQuery, SalesSummaryDto> getSummary)
    {
        _createSale = createSale;
        _getSales = getSales;
        _getSale = getSale;
        _getPrice = getPrice;
        _getSummary = getSummary;
    }

    /// <summary>Records a sale against the caller's open shift and returns it with its receipt data.</summary>
    [HttpPost]
    [Authorize(Roles = "Administrator,Pharmacist,Cashier")]
    [ProducesResponseType<SaleDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateSaleCommand command, CancellationToken cancellationToken) =>
        FromResult(
            await _createSale.HandleAsync(command, cancellationToken),
            StatusCodes.Status201Created);

    /// <summary>Sales history with the filters of the sales screen.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<SaleSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSales(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] PaymentType? paymentType,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _getSales.HandleAsync(
            new GetSalesQuery(from, to, paymentType, search, page, pageSize),
            cancellationToken));

    /// <summary>Count, total and average for the same filters, across every page.</summary>
    [HttpGet("summary")]
    [ProducesResponseType<SalesSummaryDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] PaymentType? paymentType,
        [FromQuery] string? search,
        CancellationToken cancellationToken = default) =>
        FromResult(await _getSummary.HandleAsync(
            new GetSalesSummaryQuery(from, to, paymentType, search),
            cancellationToken));

    /// <summary>One sale with its lines, batch allocations and receipt data.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<SaleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSale(int id, CancellationToken cancellationToken) =>
        FromResult(await _getSale.HandleAsync(new GetSaleQuery(id), cancellationToken));

    /// <summary>Selling price per unit for one item, from its newest purchase line.</summary>
    [HttpGet("price/{itemId:int}")]
    [ProducesResponseType<SalePriceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPrice(int itemId, CancellationToken cancellationToken) =>
        FromResult(await _getPrice.HandleAsync(new GetSalePriceQuery(itemId), cancellationToken));
}
