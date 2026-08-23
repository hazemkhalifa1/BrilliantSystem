using MediatR;

namespace BrilliantSystem.Application.Common;

/// <summary>
/// Marker interface for a CQRS command (a request that mutates state).
/// TResponse is covariant so handlers can return the most derived type.
/// </summary>
public interface ICommand<out TResponse> : IRequest<TResponse>;
