using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Common.Messaging;

/// <summary>An operation that changes state.</summary>
public interface ICommand<TResponse>;

/// <summary>Handles one command type. Registered in DI by <c>AddApplication</c>.</summary>
public interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
