using Pharmacy.Application.DTOs.Backup;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Reads the whole database into one portable document, and writes one back.</summary>
public interface IBackupRepository
{
    Task<BackupDto> ExportAsync(CancellationToken cancellationToken);

    /// <summary>True when the database already holds data, so a restore would collide with it.</summary>
    Task<bool> HasDataAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Writes a backup into an empty database. Ids are reassigned by the database and references are
    /// remapped, so a backup taken on one machine restores cleanly on another.
    /// </summary>
    Task<RestoreSummaryDto> RestoreAsync(BackupDto backup, CancellationToken cancellationToken);
}
