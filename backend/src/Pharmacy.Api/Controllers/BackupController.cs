using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Backup.Commands.RestoreBackup;
using Pharmacy.Application.Features.Backup.Queries.ExportBackup;
using Pharmacy.Application.Features.Backup.Queries.GetBackupStatus;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// Backup and restore of the pharmacy's data as one portable JSON file. For a SQL Server deployment the
/// native <c>BACKUP DATABASE</c> remains the production path; this is the portable copy that works on any
/// provider and can be carried between machines.
/// </summary>
[Route("api/backup")]
[Authorize(Roles = "Administrator")]
public sealed class BackupController : ApiControllerBase
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly ISender _sender;

    public BackupController(ISender sender) => _sender = sender;

    /// <summary>Whether the database holds data, so the screen knows if a restore would be refused.</summary>
    [HttpGet("status")]
    [AllowAnonymous]
    [ProducesResponseType<BackupStatusDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetBackupStatusQuery(), cancellationToken));

    /// <summary>The whole database as a downloadable JSON file.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var result = await _sender.SendAsync(new ExportBackupQuery(), cancellationToken);

        if (result.IsFailure)
        {
            return FromResult(result);
        }

        var json = JsonSerializer.SerializeToUtf8Bytes(result.Value, SerializerOptions);
        var fileName = $"pharmacy-backup-{DateTime.Now:yyyyMMdd-HHmm}.json";

        return File(json, "application/json", fileName);
    }

    /// <summary>
    /// Bootstrap restore for a server that has no accounts yet: the only way back in when the database
    /// is empty and nobody can sign in. It refuses as soon as any account exists, so it cannot be used
    /// to overwrite a running pharmacy.
    /// </summary>
    [HttpPost("restore-fresh")]
    [AllowAnonymous]
    [ProducesResponseType<RestoreSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RestoreFresh(
        [FromBody] BackupDto backup,
        CancellationToken cancellationToken)
    {
        var status = await _sender.SendAsync(new GetBackupStatusQuery(), cancellationToken);

        if (status.IsFailure)
        {
            return FromResult(status);
        }

        if (status.Value.HasData)
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "قاعدة البيانات تحتوي على بيانات بالفعل. سجّل الدخول ثم استخدم /api/backup/restore.");
        }

        return FromResult(await _sender.SendAsync(new RestoreBackupCommand(backup), cancellationToken));
    }

    /// <summary>Restores a backup file into an empty database.</summary>
    [HttpPost("restore")]
    [ProducesResponseType<RestoreSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restore(
        [FromBody] BackupDto backup,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new RestoreBackupCommand(backup), cancellationToken));
}
