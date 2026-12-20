using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyBridge.Contracts;
using PharmacyBridge.Data;
using PharmacyBridge.Models;

namespace PharmacyBridge.Controllers;

/// <summary>
/// Where the pharmacy system uploads its financial copy. Every call is authenticated with the shared
/// API key; the owner never calls this, only reads what it stored.
/// </summary>
[ApiController]
[Route("api/reports/snapshots")]
public sealed class ReportSnapshotsController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly BridgeDbContext _db;
    private readonly ILogger<ReportSnapshotsController> _logger;

    public ReportSnapshotsController(BridgeDbContext db, ILogger<ReportSnapshotsController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>Stores one copy of the numbers and answers with the link the owner can open.</summary>
    [HttpPost]
    [ProducesResponseType<ReportSnapshotResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload([FromBody] ReportSnapshotRequest request, CancellationToken cancellationToken)
    {
        if (request.PeriodTo < request.PeriodFrom)
        {
            ModelState.AddModelError(nameof(request.PeriodTo), "PeriodTo is before PeriodFrom.");
            return ValidationProblem(ModelState);
        }

        var snapshot = new ReportSnapshot
        {
            BranchName = string.IsNullOrWhiteSpace(request.BranchName) ? null : request.BranchName.Trim(),
            GeneratedAtUtc = request.GeneratedAtUtc == default ? DateTime.UtcNow : request.GeneratedAtUtc,
            PeriodFrom = request.PeriodFrom,
            PeriodTo = request.PeriodTo,
            SalesTotal = request.SalesTotal,
            SalesCount = request.SalesCount,
            PurchasesTotal = request.PurchasesTotal,
            SupplierOwed = request.SupplierOwed,
            PayloadJson = JsonSerializer.Serialize(request, JsonOptions),
            ReceivedAtUtc = DateTime.UtcNow
        };

        _db.ReportSnapshots.Add(snapshot);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Stored report snapshot {PublicId} for period {From:yyyy-MM-dd}..{To:yyyy-MM-dd}.",
            snapshot.PublicId,
            snapshot.PeriodFrom,
            snapshot.PeriodTo);

        return CreatedAtAction(
            nameof(Get),
            new { publicId = snapshot.PublicId },
            new ReportSnapshotResponse(snapshot.PublicId, snapshot.ReceivedAtUtc, "/owner"));
    }

    /// <summary>The newest copies, newest first, for the pharmacy system to confirm what is online.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ReportSnapshotResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] int limit = 10, CancellationToken cancellationToken = default)
    {
        var rows = await _db.ReportSnapshots
            .AsNoTracking()
            .OrderByDescending(snapshot => snapshot.GeneratedAtUtc)
            .Take(Math.Clamp(limit, 1, 50))
            .Select(snapshot => new ReportSnapshotResponse(snapshot.PublicId, snapshot.ReceivedAtUtc, "/owner"))
            .ToListAsync(cancellationToken);

        return Ok(rows);
    }

    [HttpGet("{publicId:guid}")]
    [ProducesResponseType<ReportSnapshotResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid publicId, CancellationToken cancellationToken)
    {
        var snapshot = await _db.ReportSnapshots
            .AsNoTracking()
            .FirstOrDefaultAsync(row => row.PublicId == publicId, cancellationToken);

        return snapshot is null
            ? NotFound(new { error = "not_found", message = "No snapshot with that id." })
            : Ok(new ReportSnapshotResponse(snapshot.PublicId, snapshot.ReceivedAtUtc, "/owner"));
    }
}
