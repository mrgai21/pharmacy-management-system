namespace Pharmacy.Infrastructure.Reminders;

/// <summary>Where the online intermediary lives and how the pharmacy authenticates to it.</summary>
public sealed class WhatsAppBridgeSettings
{
    public const string SectionName = "WhatsAppBridge";

    public string BaseUrl { get; set; } = "http://localhost:5299";

    /// <summary>Shared key the bridge checks in the X-Api-Key header.</summary>
    public string ApiKey { get; set; } = string.Empty;
}
