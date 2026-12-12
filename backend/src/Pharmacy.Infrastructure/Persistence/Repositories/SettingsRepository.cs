using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class SettingsRepository : ISettingsRepository
{
    private readonly PharmacyDbContext _db;

    public SettingsRepository(PharmacyDbContext db) => _db = db;

    public async Task<IReadOnlyDictionary<string, string?>> GetAllAsync(CancellationToken cancellationToken) =>
        await _db.Settings
            .AsNoTracking()
            .ToDictionaryAsync(setting => setting.Key, setting => setting.Value, cancellationToken);

    public async Task SetAsync(string key, string? value, CancellationToken cancellationToken)
    {
        var setting = await _db.Settings.FirstOrDefaultAsync(row => row.Key == key, cancellationToken);

        if (setting is null)
        {
            _db.Settings.Add(new Setting { Key = key, Value = value });
            return;
        }

        setting.Value = value;
    }
}
