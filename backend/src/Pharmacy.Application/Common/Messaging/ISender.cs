using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Common.Messaging;

/// <summary>
/// The CQRS entry point: a controller hands a command or a query to the sender and gets a result
/// back. It does not know which handler runs, so a slice can gain a decorator (logging, timing,
/// validation) without touching a single controller.
/// </summary>
public interface ISender
{
    Task<Result<TResponse>> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken);

    Task<Result<TResponse>> SendAsync<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken);
}
