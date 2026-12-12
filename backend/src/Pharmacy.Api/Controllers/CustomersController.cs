using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Models;
using Pharmacy.Application.Features.Customers.Commands.AdjustCustomerAccount;
using Pharmacy.Application.Features.Customers.Commands.RecordCustomerPayment;
using Pharmacy.Application.Features.Customers.Commands.RegisterCustomer;
using Pharmacy.Application.Features.Customers.Commands.SetChronicDiseases;
using Pharmacy.Application.Features.Customers.Commands.UpdateCustomer;
using Pharmacy.Application.Features.Customers.Queries.GetCustomer;
using Pharmacy.Application.Features.Customers.Queries.GetCustomerAccount;
using Pharmacy.Application.Features.Customers.Queries.SearchCustomers;

namespace Pharmacy.Api.Controllers;

/// <summary>Patients and the chronic diseases recorded for them.</summary>
[Route("api/customers")]
[Authorize(Roles = "Administrator,Pharmacist,Supervisor,Cashier")]
public sealed class CustomersController : ApiControllerBase
{
    private readonly ISender _sender;

    public CustomersController(ISender sender) => _sender = sender;

    /// <summary>Finds a patient by name, code or phone.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResult<CustomerSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new SearchCustomersQuery(search, page, pageSize), cancellationToken));

    /// <summary>
    /// Registers a patient. The pharmacist enters the demographics and ticks the chronic diseases the
    /// patient has; the system assigns the patient code.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [Authorize(Policy = "perm:customers.manage")]
    [ProducesResponseType<CustomerDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCustomerCommand command,
        CancellationToken cancellationToken) =>
        FromResult(
            await _sender.SendAsync(command, cancellationToken),
            StatusCodes.Status201Created);

    /// <summary>One patient with the chronic diseases recorded for them.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<CustomerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetCustomerQuery(id), cancellationToken));

    /// <summary>
    /// Replaces the chronic diseases recorded for a patient, from the fixed list on the follow-up
    /// sheet. Diseases that stay keep their diagnosis date and notes.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrator,Pharmacist")]
    [Authorize(Policy = "perm:customers.manage")]
    [ProducesResponseType<CustomerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateCustomerRequest request,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(
            new UpdateCustomerCommand(
                id,
                request.FullName,
                request.Phone,
                request.Phone2,
                request.Address,
                request.IsActive,
                request.ChronicDiseases,
                request.CreditLimit),
            cancellationToken));

    [HttpPut("{id:int}/chronic-diseases")]
    [Authorize(Policy = "perm:customers.manage")]
    [ProducesResponseType<CustomerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetChronicDiseases(
        int id,
        [FromBody] SetChronicDiseasesRequest request,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(
            new SetCustomerChronicDiseasesCommand(id, request.Diseases),
            cancellationToken));

    /// <summary>
    /// A patient's account (آجل): what they owe now, what the agreed limit leaves them, and the lines of
    /// the statement for the period asked for.
    /// </summary>
    [HttpGet("{id:int}/account")]
    [ProducesResponseType<CustomerAccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Account(
        int id,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetCustomerAccountQuery(id, from, to), cancellationToken));

    /// <summary>A payment against what the patient owes. Cash goes into the employee's open drawer.</summary>
    [HttpPost("{id:int}/payments")]
    [Authorize(Policy = "perm:customers.manage")]
    [ProducesResponseType<CustomerAccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RecordPayment(
        int id,
        [FromBody] RecordPaymentRequest request,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(
            new RecordCustomerPaymentCommand(id, request.Amount, request.Method, request.Note),
            cancellationToken));

    /// <summary>A correction to an account. Only an administrator may change what a patient owes.</summary>
    [HttpPost("{id:int}/adjustments")]
    [Authorize(Roles = "Administrator")]
    [ProducesResponseType<CustomerAccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Adjust(
        int id,
        [FromBody] AdjustAccountRequest request,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(
            new AdjustCustomerAccountCommand(id, request.Amount, request.Note),
            cancellationToken));

    public sealed record SetChronicDiseasesRequest(IReadOnlyList<Domain.Enums.ChronicDisease> Diseases);
}
