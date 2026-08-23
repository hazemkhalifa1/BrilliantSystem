using MediatR;

namespace BrilliantSystem.Application.Common;

/// <summary>
/// Base contract for a query handler. Inherits <see cref="IRequestHandler{TRequest,TResponse}"/>
/// so MediatR discovers it through its regular assembly scanning while we
/// keep the command/query naming discipline enforced by the type system.
/// </summary>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;
