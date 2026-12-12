using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyBridge.Contracts;
using PharmacyBridge.Data;
using PharmacyBridge.Models;

namespace PharmacyBridge.Controllers;

/// <summary>
/// What the pharmacy system calls. It accepts one medication reminder at a time and stores it for
/// the background worker to send when its time comes.
/// </summary>
[ApiController]
[Route("api/reminders")]
public sealed class RemindersController : ControllerBase
{
    private readonly BridgeDbContext _db;
    private readonly ILogger<RemindersController> _logger;

    public RemindersController(BridgeDbContext db, ILogger<RemindersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// Accepts a reminder from the pharmacy system. Posting the same schedule and time twice
    /// returns the reminder already stored instead of creating a duplicate.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<ReminderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ReminderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ReminderRequest request, CancellationToken cancellationToken)
    {
        if (request.NextReminderTime == default)
        {
            ModelState.AddModelError(nameof(request.NextReminderTime), "NextReminderTime is required.");
            return ValidationProblem(ModelState);
        }

        var reminderTime = request.NextReminderTime.Kind == DateTimeKind.Utc
            ? request.NextReminderTime
            : request.NextReminderTime.ToUniversalTime();

        if (!string.IsNullOrWhiteSpace(request.SourceScheduleId))
        {
            var existing = await _db.Reminders.FirstOrDefaultAsync(
                r => r.SourceScheduleId == request.SourceScheduleId && r.NextReminderTime == reminderTime,
                cancellationToken);

            if (existing is not null)
            {
                _logger.LogInformation("Reminder for schedule {Schedule} at {Time} already stored.", request.SourceScheduleId, reminderTime);
                return Ok(ToResponse(existing));
            }
        }

        var reminder = new PatientReminder
        {
            SourceScheduleId = string.IsNullOrWhiteSpace(request.SourceScheduleId) ? null : request.SourceScheduleId.Trim(),
            PatientName = request.PatientName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            MedicineName = request.MedicineName.Trim(),
            Dose = request.Dose.Trim(),
            NextReminderTime = reminderTime,
            Status = ReminderStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Reminders.Add(reminder);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Reminder {Id} accepted for {Patient} at {Time}.", reminder.Id, reminder.PatientName, reminderTime);

        return CreatedAtAction(nameof(GetById), new { id = reminder.Id }, ToResponse(reminder));
    }

    /// <summary>Reads back one reminder and what happened to it.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ReminderResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var reminder = await _db.Reminders.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return reminder is null
            ? NotFound(new { error = "not_found", message = $"No reminder with id {id}." })
            : Ok(ToResponse(reminder));
    }

    private static ReminderResponse ToResponse(PatientReminder reminder) => new(
        reminder.Id,
        reminder.PatientName,
        reminder.MedicineName,
        reminder.Dose,
        reminder.NextReminderTime,
        reminder.Status.ToString());
}
