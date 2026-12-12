namespace Pharmacy.Infrastructure.Security;

/// <summary>
/// Token settings, bound from the "Jwt" configuration section. The signing key must never be
/// committed: supply it with user-secrets or an environment variable (Jwt__SigningKey).
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "PharmacyManagement";

    public string Audience { get; set; } = "PharmacyManagementClient";

    public string SigningKey { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 480;
}
