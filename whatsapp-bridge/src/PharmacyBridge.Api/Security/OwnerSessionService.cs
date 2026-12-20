using Microsoft.EntityFrameworkCore;
using PharmacyBridge.Data;
using PharmacyBridge.Models;

namespace PharmacyBridge.Security;

/// <summary>
/// Signs the owner in and out. A session is a random token in an HttpOnly cookie; the database keeps
/// only its hash, so a copy of the database cannot be used to sign in.
/// </summary>
public sealed class OwnerSessionService
{
    public const string CookieName = "bridge_owner";
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7);

    private readonly BridgeDbContext _db;
    private readonly ILogger<OwnerSessionService> _logger;

    public OwnerSessionService(BridgeDbContext db, ILogger<OwnerSessionService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<bool> SignInAsync(string? userName, string? password, CancellationToken cancellationToken)
    {
        var account = await _db.OwnerAccounts.FirstOrDefaultAsync(cancellationToken);

        if (account is null || !string.Equals(account.UserName, userName?.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!OwnerCredentials.Verify(password ?? string.Empty, account.PasswordHash))
        {
            _logger.LogWarning("A wrong owner password was tried for {UserName}.", userName);
            return false;
        }

        account.LastLoginAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<string> OpenAsync(CancellationToken cancellationToken)
    {
        var token = OwnerCredentials.NewToken();

        _db.OwnerSessions.Add(new OwnerSession
        {
            TokenHash = OwnerCredentials.HashToken(token),
            ExpiresAtUtc = DateTime.UtcNow.Add(Lifetime)
        });

        // Anything already expired is not worth keeping.
        var stale = await _db.OwnerSessions
            .Where(session => session.ExpiresAtUtc < DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        if (stale.Count > 0)
        {
            _db.OwnerSessions.RemoveRange(stale);
        }

        await _db.SaveChangesAsync(cancellationToken);

        return token;
    }

    public async Task<bool> IsSignedInAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (!request.Cookies.TryGetValue(CookieName, out var token) || string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        var hash = OwnerCredentials.HashToken(token);
        var now = DateTime.UtcNow;

        return await _db.OwnerSessions.AnyAsync(
            session => session.TokenHash == hash && session.RevokedAtUtc == null && session.ExpiresAtUtc > now,
            cancellationToken);
    }

    public async Task SignOutAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        if (!request.Cookies.TryGetValue(CookieName, out var token) || string.IsNullOrWhiteSpace(token))
        {
            return;
        }

        var hash = OwnerCredentials.HashToken(token);
        var session = await _db.OwnerSessions.FirstOrDefaultAsync(row => row.TokenHash == hash, cancellationToken);

        if (session is not null)
        {
            session.RevokedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
