namespace Pharmacy.Application.DTOs.Settings;

/// <summary>The settings screen, filled from the database (FR-CFG-01).</summary>
public sealed record SettingsDto(
    string PharmacyName,
    string? PharmacyPhone,
    string? PharmacyAddress,
    string? ReceiptFooter,
    int ReturnWindowDays,
    int ExpiryAlertDays);

/// <summary>What the administrator saves from the settings screen.</summary>
public sealed record UpdateSettingsRequest(
    string PharmacyName,
    string? PharmacyPhone,
    string? PharmacyAddress,
    string? ReceiptFooter,
    int ReturnWindowDays,
    int ExpiryAlertDays);
