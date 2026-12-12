namespace PharmacyBridge.Services;

/// <summary>
/// WhatsApp Business Cloud API settings. Nothing secret lives in the repository: PhoneNumberId,
/// AccessToken and BusinessAccountId come from user-secrets or environment variables
/// (WhatsApp__AccessToken and so on). Until they exist, Provider stays "Mock".
/// </summary>
public sealed class WhatsAppSettings
{
    public const string SectionName = "WhatsApp";

    /// <summary>"Mock" writes the message to the log; "CloudApi" calls the real Graph API.</summary>
    public string Provider { get; set; } = "Mock";

    /// <summary>Graph API version, e.g. v21.0.</summary>
    public string ApiVersion { get; set; } = "v21.0";

    /// <summary>The WhatsApp Business phone number id that sends the reminders.</summary>
    public string? PhoneNumberId { get; set; }

    /// <summary>Permanent access token of the WhatsApp Business app.</summary>
    public string? AccessToken { get; set; }

    /// <summary>WhatsApp Business account id (WABA), kept for template management.</summary>
    public string? BusinessAccountId { get; set; }

    /// <summary>Approved message template used for reminders.</summary>
    public string TemplateName { get; set; } = "medication_reminder";

    /// <summary>Template language code, e.g. ar or ar_EG.</summary>
    public string TemplateLanguage { get; set; } = "ar";

    public int RequestTimeoutSeconds { get; set; } = 30;
}
