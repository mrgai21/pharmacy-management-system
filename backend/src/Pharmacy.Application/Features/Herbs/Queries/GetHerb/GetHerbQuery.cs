using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Herbs.Queries.GetHerb;

/// <summary>One herb's monograph, with the diseases it is used for.</summary>
public sealed record GetHerbQuery(int Id) : IQuery<HerbDto>;
