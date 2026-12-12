using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Backup.Queries.GetBackupStatus;

public sealed class GetBackupStatusQueryHandler : IQueryHandler<GetBackupStatusQuery, BackupStatusDto>
{
    private readonly IBackupRepository _backup;

    public GetBackupStatusQueryHandler(IBackupRepository backup) => _backup = backup;

    public async Task<Result<BackupStatusDto>> HandleAsync(
        GetBackupStatusQuery query,
        CancellationToken cancellationToken) =>
        new BackupStatusDto(await _backup.HasDataAsync(cancellationToken), 1);
}
