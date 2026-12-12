using Pharmacy.Application.Common.Results;

namespace Pharmacy.Application.Common.Messaging;

/// <summary>A read operation. Each vertical slice defines one query and one handler for it.</summary>
public interface IQuery<TResponse>;

/// <summary>Handles one query type. Registered in DI by <c>AddApplication</c>.</summary>
public interface IQueryHandler<in TQuery, TResponse> where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
