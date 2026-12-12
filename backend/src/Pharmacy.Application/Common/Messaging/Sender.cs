using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Common.Messaging;

/// <summary>
/// Resolves the handler for the runtime type of the message and invokes it. The reflection lookup is
/// cached per handler type, so the cost is paid once per message type and not per request.
/// </summary>
public sealed class Sender : ISender
{
    private static readonly ConcurrentDictionary<Type, MethodInfo> HandleMethods = new();

    private readonly IServiceProvider _services;

    public Sender(IServiceProvider services) => _services = services;

    public Task<Result<TResponse>> SendAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken) =>
        InvokeAsync<TResponse>(typeof(ICommandHandler<,>), command, cancellationToken);

    public Task<Result<TResponse>> SendAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken) =>
        InvokeAsync<TResponse>(typeof(IQueryHandler<,>), query, cancellationToken);

    private Task<Result<TResponse>> InvokeAsync<TResponse>(
        Type openHandlerType,
        object message,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        var handlerType = openHandlerType.MakeGenericType(message.GetType(), typeof(TResponse));
        var handler = _services.GetService(handlerType)
            ?? throw new InvalidOperationException(
                $"No handler is registered for {message.GetType().Name}. Register it in Application/DependencyInjection.cs.");

        var handleMethod = HandleMethods.GetOrAdd(
            handlerType,
            type => type.GetMethod("HandleAsync")
                ?? throw new InvalidOperationException($"{type.Name} has no HandleAsync method."));

        return (Task<Result<TResponse>>)handleMethod.Invoke(handler, [message, cancellationToken])!;
    }
}
