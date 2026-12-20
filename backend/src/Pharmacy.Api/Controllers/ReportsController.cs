using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Reports.Queries.GetDebtReport;
using Pharmacy.Application.Features.Reports.Commands.SetOwnerAccount;
using Pharmacy.Application.Features.Reports.Commands.ShareFinancialReport;
using Pharmacy.Application.Features.Reports.Queries.GetPurchasesReport;
using Pharmacy.Application.Features.Reports.Queries.GetSalesReport;
using Pharmacy.Application.Features.Reports.Queries.GetStockReport;

namespace Pharmacy.Api.Controllers;

public sealed record SetOwnerAccountRequest(string? UserName, string? Password);

/// <summary>The reports the supervisor reads: sales over a period, and where the stock money sits.</summary>
[Route("api/reports")]
[Authorize(Policy = "perm:reports.view")]
public sealed class ReportsController : ApiControllerBase
{
    private readonly ISender _sender;

    public ReportsController(ISender sender) => _sender = sender;

    [HttpGet("sales")]
    [ProducesResponseType<SalesReportDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Sales(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetSalesReportQuery(from, to), cancellationToken));

    /// <summary>What the pharmacy bought over a period, by day, supplier and item (FR-RPT-03).</summary>
    [HttpGet("purchases")]
    [ProducesResponseType<PurchasesReportDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Purchases(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetPurchasesReportQuery(from, to), cancellationToken));

    /// <summary>Who owes the pharmacy money and who is over their limit (FR-RPT-05).</summary>
    [HttpGet("debts")]
    [ProducesResponseType<DebtReportDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Debts(CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetDebtReportQuery(), cancellationToken));

    /// <summary>Puts a fresh copy of these numbers online, where the owner can open them from a phone.</summary>
    [HttpPost("share")]
    [ProducesResponseType<FinancialShareDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Share([FromQuery] int? days, CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new ShareFinancialReportCommand(days), cancellationToken));

    /// <summary>
    /// Creates the owner's own login on the online service, during setup. It belongs to the owner alone:
    /// no staff account can use it and there is no sign-up page anywhere.
    /// </summary>
    [HttpPost("owner-account")]
    [Authorize(Policy = "perm:settings.manage")]
    [ProducesResponseType<OwnerAccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetOwnerAccount(
        SetOwnerAccountRequest request,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new SetOwnerAccountCommand(request.UserName, request.Password), cancellationToken));

    [HttpGet("stock")]
    [ProducesResponseType<StockReportDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Stock(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetStockReportQuery(), cancellationToken));
}
