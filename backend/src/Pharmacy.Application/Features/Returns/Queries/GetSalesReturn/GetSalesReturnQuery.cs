using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Returns.Queries.GetSalesReturn;

public sealed record GetSalesReturnQuery(int Id) : IQuery<SalesReturnDto>;
