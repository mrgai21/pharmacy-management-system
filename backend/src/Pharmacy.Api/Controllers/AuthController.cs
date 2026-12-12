using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Features.Auth.Login;
using Pharmacy.Domain.Enums;

namespace Pharmacy.Api.Controllers;

/// <summary>Sign-in and "who am I".</summary>
[Route("api/auth")]
public sealed class AuthController : ApiControllerBase
{
    private readonly ICommandHandler<LoginCommand, LoginResponse> _login;
    private readonly ICurrentUser _currentUser;

    public AuthController(
        ICommandHandler<LoginCommand, LoginResponse> login,
        ICurrentUser currentUser)
    {
        _login = login;
        _currentUser = currentUser;
    }

    /// <summary>Signs a user in and returns a JWT for the following requests.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken) =>
        FromResult(await _login.HandleAsync(command, cancellationToken));

    /// <summary>Returns the identity carried by the current token, so the app can restore a session.</summary>
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
        {
            return Unauthorized();
        }

        return Ok(new
        {
            id = _currentUser.UserId,
            userName = _currentUser.UserName,
            role = _currentUser.Role?.ToString(),
            roleLabel = _currentUser.Role?.ToArabic(),
            permissions = _currentUser.Permissions
        });
    }
}
