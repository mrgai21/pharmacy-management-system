using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Pharmacy.Api.Middleware;
using Pharmacy.Api.Services;
using Pharmacy.Application;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Infrastructure;
using Pharmacy.Infrastructure.Persistence;
using Pharmacy.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHostedService<InventoryAlertWorker>();

// The owner's online copy keeps itself current, the way a messaging app does, whenever there is a line.
builder.Services.Configure<Pharmacy.Api.BackgroundServices.OwnerSyncSettings>(
    builder.Configuration.GetSection(Pharmacy.Api.BackgroundServices.OwnerSyncSettings.SectionName));
builder.Services.AddHostedService<Pharmacy.Api.BackgroundServices.OwnerReportSyncWorker>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUserService>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Enums travel as their names ("Tablets", not 11), which keeps the API readable and stable.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddProblemDetails();

// Authentication: JWT bearer issued by /api/auth/login.
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.SigningKey) || jwtSettings.SigningKey.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:SigningKey is missing or shorter than 32 characters. Set it with user-secrets or the Jwt__SigningKey environment variable.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

// Endpoints guarded by a permission key: "perm:items.create" is the whole wiring.
builder.Services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationPolicyProvider, Pharmacy.Api.Security.PermissionPolicyProvider>();
builder.Services.AddSingleton<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, Pharmacy.Api.Security.PermissionAuthorizationHandler>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins(
            builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? ["http://localhost:5173"])
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Pharmacy Management API",
        Version = "v1",
        Description = "API for the pharmacy management and patient follow-up system (graduation project)."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the access token returned by POST /api/auth/login."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        { new OpenApiSecuritySchemeReference("Bearer", document), new List<string>() }
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Pharmacy Management API v1");
    options.DocumentTitle = "Pharmacy Management API";
});

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", timeUtc = DateTime.UtcNow })).AllowAnonymous();

// Bring the database up to date, then seed development data when there is none.
if (app.Configuration.GetValue("Database:InitialiseOnStartup", true))
{
    await DatabaseInitializer.InitialiseAsync(app.Services);

    if (app.Configuration.GetValue("Database:SeedOnStartup", app.Environment.IsDevelopment()))
    {
        await DatabaseSeeder.SeedAsync(app.Services);
    }
}

await app.RunAsync();

/// <summary>Entry point marker so integration tests can host the API.</summary>
public partial class Program;
