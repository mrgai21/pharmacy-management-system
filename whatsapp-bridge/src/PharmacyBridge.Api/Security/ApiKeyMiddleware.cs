using System.Security.Cryptography;
using System.Text;

namespace PharmacyBridge.Security;

/// <summary>
/// The pharmacy system authenticates with a shared API key in the X-Api-Key header. The key comes
/// from configuration (Bridge:ApiKey) and is compared in constant time. In production the endpoint
/// also runs over HTTPS, so the key and the patient data are encrypted in transit.
/// </summary>
public sealed class ApiKeyMiddleware
{
    public const string HeaderName = "X-Api-Key";

    private readonly RequestDelegate _next;
    private readonly byte[] _expectedKey;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _logger = logger;

        var configured = configuration["Bridge:ApiKey"];

        if (string.IsNullOrWhiteSpace(configured) || configured.Length < 16)
        {
            throw new InvalidOperationException(
                "Bridge:ApiKey is missing or shorter than 16 characters. Set it with user-secrets (Bridge:ApiKey) or the Bridge__ApiKey environment variable.");
        }

        _expectedKey = Encoding.UTF8.GetBytes(configured);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var provided) || provided.Count == 0)
        {
            await RejectAsync(context, "Missing X-Api-Key header.");
            return;
        }

        var providedBytes = Encoding.UTF8.GetBytes(provided[0] ?? string.Empty);

        if (!CryptographicOperations.FixedTimeEquals(providedBytes, _expectedKey))
        {
            await RejectAsync(context, "Invalid API key.");
            return;
        }

        await _next(context);
    }

    private async Task RejectAsync(HttpContext context, string reason)
    {
        _logger.LogWarning("Rejected {Method} {Path}: {Reason}", context.Request.Method, context.Request.Path, reason);

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = "unauthorized", reason });
    }
}
