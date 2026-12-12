using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Features.Herbs.Queries.GetHerb;

public sealed class GetHerbQueryHandler : IQueryHandler<GetHerbQuery, HerbDto>
{
    private readonly IHerbRepository _herbs;

    public GetHerbQueryHandler(IHerbRepository herbs) => _herbs = herbs;

    public async Task<Result<HerbDto>> HandleAsync(GetHerbQuery query, CancellationToken cancellationToken)
    {
        var herb = await _herbs.GetAsync(query.Id, cancellationToken);

        return herb is null ? Error.NotFound("لا يوجد عشب بهذا الرقم.") : herb;
    }
}
