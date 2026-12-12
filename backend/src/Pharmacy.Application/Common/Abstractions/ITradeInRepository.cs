using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Persistence for the counter exchanges.</summary>
public interface ITradeInRepository
{
    Task<TradeIn?> GetByIdAsync(int id, CancellationToken cancellationToken);

    void Add(TradeIn tradeIn);
}
