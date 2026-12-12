using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Backup.Queries.ExportBackup;

/// <summary>Reads the whole database into one portable document.</summary>
public sealed record ExportBackupQuery : IQuery<BackupDto>;
