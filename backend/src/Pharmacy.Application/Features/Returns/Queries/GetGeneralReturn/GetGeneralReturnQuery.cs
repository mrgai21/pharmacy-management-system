using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Returns.Queries.GetGeneralReturn;

public sealed record GetGeneralReturnQuery(int Id) : IQuery<GeneralReturnDto>;
