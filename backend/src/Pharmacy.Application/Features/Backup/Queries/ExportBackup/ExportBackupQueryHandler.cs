using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Backup.Queries.ExportBackup;

public sealed class ExportBackupQueryHandler : IQueryHandler<ExportBackupQuery, BackupDto>
{
    private readonly IBackupRepository _backup;

    public ExportBackupQueryHandler(IBackupRepository backup) => _backup = backup;

    public async Task<Result<BackupDto>> HandleAsync(ExportBackupQuery query, CancellationToken cancellationToken) =>
        await _backup.ExportAsync(cancellationToken);
}
