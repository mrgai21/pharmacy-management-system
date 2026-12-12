using Microsoft.EntityFrameworkCore;
using Pharmacy.DevTools.Api;
using Pharmacy.Domain.Enums;
using Pharmacy.Infrastructure;
using Pharmacy.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<HerbalImport>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// The tool runs on its own port and holds no user accounts of its own: one access key, set in
// configuration (DevTools:AccessKey), gates every API call. The page asks for it and keeps it in the
// browser session only.
var accessKey = app.Configuration["DevTools:AccessKey"];

if (string.IsNullOrWhiteSpace(accessKey))
{
    app.Logger.LogWarning("DevTools:AccessKey is empty. Every API call will be refused until it is set.");
}

app.Use(async (context, next) =>
{
    if (!context.Request.Path.StartsWithSegments("/api"))
    {
        await next();
        return;
    }

    var provided = context.Request.Headers["X-Dev-Tools-Key"].ToString();

    if (string.IsNullOrWhiteSpace(accessKey) || !string.Equals(provided, accessKey, StringComparison.Ordinal))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { error = "مفتاح الأداة غير صحيح." });
        return;
    }

    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/status", async (PharmacyDbContext db, CancellationToken cancellationToken) => Results.Ok(new
{
    database = db.Database.ProviderName,
    diseases = await db.Diseases.CountAsync(cancellationToken),
    monographs = await db.Monographs.CountAsync(cancellationToken),
    herbItems = await db.Items.CountAsync(item => item.Category == ItemCategory.Herbs, cancellationToken),
    branches = await db.Branches.CountAsync(cancellationToken),
    schemaVersion = HerbalImport.SupportedSchemaVersion
}));

app.MapPost("/api/preview", async (IFormFile file, HerbalImport import, CancellationToken cancellationToken) =>
{
    var bytes = await ReadAsync(file, cancellationToken);

    if (bytes is null)
    {
        return Results.BadRequest(new { error = "الملف فارغ أو أكبر من 5 ميجابايت." });
    }

    var (preview, _, _) = await import.ReadAsync(bytes, cancellationToken);

    return Results.Ok(preview);
}).DisableAntiforgery();

app.MapPost("/api/import", async (IFormFile file, HerbalImport import, CancellationToken cancellationToken) =>
{
    var bytes = await ReadAsync(file, cancellationToken);

    if (bytes is null)
    {
        return Results.BadRequest(new { error = "الملف فارغ أو أكبر من 5 ميجابايت." });
    }

    var (preview, parsed, _) = await import.ReadAsync(bytes, cancellationToken);

    if (!preview.CanImport || parsed is null)
    {
        return Results.BadRequest(preview);
    }

    var result = await import.ApplyAsync(parsed, cancellationToken);

    return Results.Ok(new { preview, result });
}).DisableAntiforgery();

app.Run();

static async Task<byte[]?> ReadAsync(IFormFile file, CancellationToken cancellationToken)
{
    if (file.Length is 0 or > 5 * 1024 * 1024)
    {
        return null;
    }

    using var memory = new MemoryStream();
    await file.CopyToAsync(memory, cancellationToken);

    return memory.ToArray();
}
