namespace Pharmacy.Domain.Enums;

/// <summary>
/// One selectable value of an enum, as the API exposes it to the frontend:
/// the stable code the client sends back, and the Arabic label shown to the pharmacist.
/// </summary>
public sealed record EnumOption(string Code, string Label);
