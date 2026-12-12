using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PharmacyBridge.Data;
using PharmacyBridge.Security;
using PharmacyBridge.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Pharmacy WhatsApp Bridge",
    Version = "v1",
    Description = "Receives medication reminders from the pharmacy system and sends them over the WhatsApp Business Cloud API."
}));

// Storage: a local SQLite file by default, no server to run.
var connectionString = builder.Configuration.GetConnectionString("Bridge") ?? "Data Source=bridge.db";
builder.Services.AddDbContext<BridgeDbContext>(options => options.UseSqlite(connectionString));

// WhatsApp: the mock by default, the real Graph API when configured.
builder.Services.Configure<WhatsAppSettings>(builder.Configuration.GetSection(WhatsAppSettings.SectionName));
builder.Services.Configure<ReminderWorkerSettings>(builder.Configuration.GetSection(ReminderWorkerSettings.SectionName));

var whatsAppProvider = builder.Configuration[$"{WhatsAppSettings.SectionName}:Provider"] ?? "Mock";

if (string.Equals(whatsAppProvider, "CloudApi", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddHttpClient<IWhatsAppSender, WhatsAppCloudApiSender>();
}
else
{
    builder.Services.AddSingleton<IWhatsAppSender, MockWhatsAppSender>();
}

builder.Services.AddHostedService<ReminderDispatchWorker>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BridgeDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseMiddleware<ApiKeyMiddleware>();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Pharmacy WhatsApp Bridge v1");
    options.DocumentTitle = "Pharmacy WhatsApp Bridge";
});

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", sender = whatsAppProvider, timeUtc = DateTime.UtcNow }));

await app.RunAsync();

/// <summary>Entry point marker for tests.</summary>
public partial class Program;
