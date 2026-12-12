using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Users.Queries.GetUsers;

namespace Pharmacy.Api.Controllers;

/// <summary>Staff accounts and the limits each one carries.</summary>
[Route("api/users")]
[Authorize(Roles = "Administrator,Supervisor")]
public sealed class UsersController : ApiControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UserListItemDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetUsersQuery(), cancellationToken));
}
