namespace Pharmacy.Application.DTOs.Audit;

public sealed record AuditEntryDto(
    int Id,
    DateTime OccurredAt,
    int? UserId,
    string UserName,
    string Action,
    string ActionLabel,
    string? EntityType,
    string? EntityId,
    string Summary);
