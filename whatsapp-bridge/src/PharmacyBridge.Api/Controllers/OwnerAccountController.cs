using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyBridge.Contracts;
using PharmacyBridge.Data;
using PharmacyBridge.Models;
using PharmacyBridge.Security;

namespace PharmacyBridge.Controllers;

/// <summary>
/// Sets the owner's login. The pharmacy system calls this with the shared API key, so the owner never
/// has to be created by hand on the server.
/// </summary>
[ApiController]
[Route("api/owner")]
public sealed class OwnerAccountController : ControllerBase
{
    private readonly BridgeDbContext _db;

    public OwnerAccountController(BridgeDbContext db) => _db = db;

    [HttpPost("password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SetPassword([FromBody] OwnerPasswordRequest request, CancellationToken cancellationToken)
    {
        var account = await _db.OwnerAccounts.FirstOrDefaultAsync(cancellationToken);

        if (account is null)
        {
            account = new OwnerAccount { UserName = request.UserName.Trim() };
            _db.OwnerAccounts.Add(account);
        }

        account.UserName = request.UserName.Trim();
        account.PasswordHash = OwnerCredentials.Hash(request.Password);

        // A new password ends every session that was open with the old one.
        var sessions = await _db.OwnerSessions.Where(session => session.RevokedAtUtc == null).ToListAsync(cancellationToken);

        foreach (var session in sessions)
        {
            session.RevokedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    /// <summary>Whether an owner login exists yet, so the pharmacy system can offer to create one.</summary>
    [HttpGet("status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken) =>
        Ok(new { configured = await _db.OwnerAccounts.AnyAsync(cancellationToken) });
}
