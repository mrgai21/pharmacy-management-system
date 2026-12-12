using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Backup.Commands.RestoreBackup;

/// <summary>
/// Writes a backup file into an empty database. It refuses when the database already holds accounts,
/// because merging two pharmacies' data is not something a restore can guess at.
/// </summary>
public sealed record RestoreBackupCommand(BackupDto Backup) : ICommand<RestoreSummaryDto>;
