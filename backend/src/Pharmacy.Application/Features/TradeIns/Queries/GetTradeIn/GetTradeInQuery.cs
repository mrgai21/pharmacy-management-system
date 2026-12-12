using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.TradeIns.Queries.GetTradeIn;

/// <summary>One exchange, as the receipt shows it.</summary>
public sealed record GetTradeInQuery(int Id) : IQuery<TradeInDto>;
