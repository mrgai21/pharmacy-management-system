using System.Reflection;
using Pharmacy.Application.Common.Abstractions;
using Pharmacy.Application.Common.Messaging;
using Pharmacy.Application.Common.Results;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Auditing;

/// <summary>
/// Wraps the sender so every command that succeeds leaves one line in the activity log. Handlers stay
/// about their own job, and a new command is covered the moment it is registered — its label comes from
/// <see cref="AuditLabels"/>, and a test fails if the label is missing.
/// </summary>
public sealed class AuditSender : ISender
{
    private readonly ISender _inner;
    private readonly IAuditRepository _audit;
    private readonly IUserRepository _users;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _unitOfWork;
    private string? _resolvedUserName;

    public AuditSender(
        ISender inner,
        IAuditRepository audit,
        IUserRepository users,
        ICurrentUser currentUser,
        IDateTimeProvider clock,
        IUnitOfWork unitOfWork)
    {
        _inner = inner;
        _audit = audit;
        _users = users;
        _currentUser = currentUser;
        _clock = clock;
        _unitOfWork = unitOfWork;
    }

    public Task<Result<TResponse>> SendAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken) =>
        RunAndRecordAsync(
            command,
            () => _inner.SendAsync(command, cancellationToken),
            cancellationToken);

    public Task<Result<TResponse>> SendAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken) =>
        _inner.SendAsync(query, cancellationToken);

    private async Task<Result<TResponse>> RunAndRecordAsync<TResponse>(
        object command,
        Func<Task<Result<TResponse>>> run,
        CancellationToken cancellationToken)
    {
        var result = await run();

        if (result.IsFailure)
        {
            return result;
        }

        try
        {
            var action = command.GetType().Name;
            AuditLabels.TryGet(action, out var summary, out var entity);

            _audit.Add(new AuditEntry
            {
                OccurredAt = _clock.UtcNow,
                UserId = _currentUser.UserId,
                UserName = await ResolveUserNameAsync(command, cancellationToken),
                Action = action,
                EntityType = entity,
                EntityId = ReadId(result.Value),
                Summary = summary
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // The work itself already succeeded and was saved; a logging failure must not turn a
            // completed sale into an error for the user.
        }

        return result;
    }

    /// <summary>
    /// The person's name as the pharmacy knows it, not the login name. A sign-in has no authenticated
    /// user yet, so it falls back to the name in the command itself.
    /// </summary>
    private async Task<string> ResolveUserNameAsync(object command, CancellationToken cancellationToken)
    {
        if (_resolvedUserName is not null)
        {
            return _resolvedUserName;
        }

        if (command.GetType().GetProperty("UserName")?.GetValue(command) is string commandUserName &&
            !string.IsNullOrWhiteSpace(commandUserName))
        {
            // A sign-in has no token yet, so the name is resolved from the account being signed into.
            var signIn = await _users.FindByUserNameAsync(commandUserName, cancellationToken);
            _resolvedUserName = signIn?.Employee?.FullName ?? commandUserName;
            return _resolvedUserName;
        }

        if (_currentUser.UserId is { } userId)
        {
            var user = await _users.FindByIdAsync(userId, cancellationToken);
            _resolvedUserName = user?.Employee?.FullName ?? user?.UserName;
        }

        return _resolvedUserName ??= _currentUser.UserName ?? "غير معروف";
    }

    private static string? ReadId<TResponse>(TResponse value)
    {
        if (value is null)
        {
            return null;
        }

        var property = typeof(TResponse).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);

        return property?.GetValue(value)?.ToString();
    }
}
