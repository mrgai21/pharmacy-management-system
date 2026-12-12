using Pharmacy.Application.Common.Messaging;

namespace Pharmacy.Application.Features.Users.Queries.GetUsers;

/// <summary>The staff accounts, with the branch and the discount ceiling each one carries.</summary>
public sealed record GetUsersQuery : IQuery<IReadOnlyList<UserListItemDto>>;
