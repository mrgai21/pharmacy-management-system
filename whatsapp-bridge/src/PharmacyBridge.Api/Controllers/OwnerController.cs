using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyBridge.Data;
using PharmacyBridge.Models;
using PharmacyBridge.Owner;
using PharmacyBridge.Security;

namespace PharmacyBridge.Controllers;

/// <summary>
/// The owner's side of the service: a login and a page of numbers. Both are plain server-rendered HTML,
/// so the owner can open them from any phone browser without installing anything.
/// </summary>
[Route("owner")]
public sealed class OwnerController : ControllerBase
{
    private readonly BridgeDbContext _db;
    private readonly OwnerSessionService _sessions;

    public OwnerController(BridgeDbContext db, OwnerSessionService sessions)
    {
        _db = db;
        _sessions = sessions;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] Guid? snapshot, CancellationToken cancellationToken)
    {
        if (!await _sessions.IsSignedInAsync(Request, cancellationToken))
        {
            return Redirect("/owner/login");
        }

        var history = await _db.ReportSnapshots
            .AsNoTracking()
            .OrderByDescending(row => row.GeneratedAtUtc)
            .Take(11)
            .ToListAsync(cancellationToken);

        var latest = snapshot is null
            ? history.FirstOrDefault()
            : await _db.ReportSnapshots.AsNoTracking().FirstOrDefaultAsync(row => row.PublicId == snapshot, cancellationToken)
              ?? history.FirstOrDefault();

        Response.Headers.CacheControl = "no-store";

        return Content(OwnerPages.DashboardPage(latest, history), "text/html; charset=utf-8");
    }

    [HttpGet("login")]
    public async Task<IActionResult> LoginPage([FromQuery] string? error, CancellationToken cancellationToken)
    {
        if (await _sessions.IsSignedInAsync(Request, cancellationToken))
        {
            return Redirect("/owner");
        }

        return Content(OwnerPages.LoginPage(error), "text/html; charset=utf-8");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] string? userName, [FromForm] string? password, CancellationToken cancellationToken)
    {
        if (!await _sessions.SignInAsync(userName, password, cancellationToken))
        {
            // The same message for a wrong user and a wrong password: nothing to learn from it.
            return Redirect("/owner/login?error=" + Uri.EscapeDataString("اسم المستخدم أو كلمة المرور غير صحيحة."));
        }

        var token = await _sessions.OpenAsync(cancellationToken);

        Response.Cookies.Append(OwnerSessionService.CookieName, token, new CookieOptions
        {
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = Request.IsHttps,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.Add(OwnerSessionService.Lifetime)
        });

        return Redirect("/owner");
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await _sessions.SignOutAsync(Request, cancellationToken);
        Response.Cookies.Delete(OwnerSessionService.CookieName, new CookieOptions { Path = "/" });

        return Redirect("/owner/login");
    }
}
