using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.MedicationPlans;
using Pharmacy.Application.Features.MedicationPlans.Commands.CreateMedicationPlan;
using Pharmacy.Application.Features.MedicationPlans.Commands.SendMedicationPlanReminders;
using Pharmacy.Application.Features.MedicationPlans.Queries.GetMedicationPlans;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// The patients' medication plans, and handing their dose times to the WhatsApp bridge (FR-10).
/// The bridge only ever receives the patient's name, phone, medicine, dose and the moment.
/// </summary>
[Route("api/medication-plans")]
[Authorize(Roles = "Administrator,Pharmacist")]
public sealed class MedicationPlansController : ApiControllerBase
{
    private readonly ISender _sender;

    public MedicationPlansController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<MedicationPlanDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] int? customerId,
        CancellationToken cancellationToken = default) =>
        FromResult(await _sender.SendAsync(new GetMedicationPlansQuery(customerId), cancellationToken));

    [HttpPost]
    [ProducesResponseType<MedicationPlanDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateMedicationPlanCommand command,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(command, cancellationToken), StatusCodes.Status201Created);

    /// <summary>Sends the plan's dose times to the bridge, which messages the patient at each one.</summary>
    [HttpPost("{id:int}/reminders")]
    [ProducesResponseType<ReminderDispatchDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SendReminders(int id, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new SendMedicationPlanRemindersCommand(id), cancellationToken));
}
