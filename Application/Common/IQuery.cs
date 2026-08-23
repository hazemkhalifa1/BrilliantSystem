using MediatR;

namespace BrilliantSystem.Application.Common;

/// <summary>
/// Marker interface for a CQRS query (a request that reads state and
/// has no side effects). TResponse is covariant so handlers can return
/// the most derived type.
/// </summary>
public interface IQuery<out TResponse> : IRequest<TResponse>;
