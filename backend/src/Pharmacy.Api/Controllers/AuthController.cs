using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Auth.Commands.Login;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Api.Controllers;

/// <summary>Sign-in and "who am I".</summary>
[Route("api/auth")]
public sealed class AuthController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _users;

    public AuthController(ISender sender, ICurrentUser currentUser, IUserRepository users)
    {
        _sender = sender;
        _currentUser = currentUser;
        _users = users;
    }

    /// <summary>Signs a user in and returns a JWT for the following requests.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken) =>
        FromResult(await _sender.SendAsync(command, cancellationToken));

    /// <summary>Returns the identity carried by the current token, so the app can restore a session.</summary>
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return Unauthorized();
        }

        // The token carries the identity; the employee's name is not in it, so it is read here and
        // the header shows a person rather than a login name after a refresh.
        var user = await _users.FindByIdAsync(_currentUser.UserId.Value, cancellationToken);

        return Ok(new
        {
            id = _currentUser.UserId,
            userName = _currentUser.UserName,
            displayName = user?.Employee?.FullName ?? user?.UserName ?? _currentUser.UserName,
            role = _currentUser.Role?.ToString(),
            roleLabel = _currentUser.Role?.ToArabic(),
            permissions = _currentUser.Permissions
        });
    }
}
