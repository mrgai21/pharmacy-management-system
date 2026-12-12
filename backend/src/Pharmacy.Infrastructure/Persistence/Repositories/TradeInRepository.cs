using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Persistence.Repositories;

public sealed class TradeInRepository : ITradeInRepository
{
    private readonly PharmacyDbContext _db;

    public TradeInRepository(PharmacyDbContext db) => _db = db;

    public Task<TradeIn?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _db.TradeIns
            .AsNoTracking()
            .Include(tradeIn => tradeIn.Customer)
            .Include(tradeIn => tradeIn.Branch)
            .Include(tradeIn => tradeIn.User)
            .Include(tradeIn => tradeIn.SalesInvoice)
                .ThenInclude(invoice => invoice!.Items)
                    .ThenInclude(line => line.Item)
            .Include(tradeIn => tradeIn.Items)
                .ThenInclude(item => item.Item)
            .FirstOrDefaultAsync(tradeIn => tradeIn.Id == id, cancellationToken);

    public void Add(TradeIn tradeIn) => _db.TradeIns.Add(tradeIn);
}
