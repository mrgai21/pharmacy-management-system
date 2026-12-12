using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.DTOs.Users;
using Pharmacy.Application.Features.Users.Commands.CreateUser;
using Pharmacy.Application.Features.Users.Commands.ResetUserPassword;
using Pharmacy.Application.Features.Users.Commands.UpdateUser;
using Pharmacy.Application.Features.Users.Queries.GetUserFormOptions;
using Pharmacy.Application.Features.Users.Queries.GetUsers;

namespace Pharmacy.Api.Controllers;

/// <summary>Staff accounts, the limits each one carries, and the rights it holds.</summary>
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

    /// <summary>Roles, permissions and branches, for the staff form.</summary>
    [HttpGet("options")]
    [Authorize(Policy = "perm:users.manage")]
    [ProducesResponseType<UserFormOptionsDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(new GetUserFormOptionsQuery(), cancellationToken));

    [HttpPost]
    [Authorize(Policy = "perm:users.manage")]
    [ProducesResponseType<UserListItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(command, cancellationToken), StatusCodes.Status201Created);

    [HttpPut("{id:int}")]
    [Authorize(Policy = "perm:users.manage")]
    [ProducesResponseType<UserListItemDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateUserCommand command,
        CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(command with { Id = id }, cancellationToken));

    [HttpPost("{id:int}/password")]
    [Authorize(Policy = "perm:users.manage")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        int id,
        [FromBody] ResetUserPasswordCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.SendAsync(command with { Id = id }, cancellationToken);

        return result.IsSuccess ? NoContent() : ProblemResponse(result.Error!);
    }
}
