using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Backup.Queries.GetBackupStatus;

/// <summary>Whether the database holds data yet, and which backup schema this build reads.</summary>
public sealed record GetBackupStatusQuery : IQuery<BackupStatusDto>;

public sealed record BackupStatusDto(bool HasData, int SchemaVersion);
