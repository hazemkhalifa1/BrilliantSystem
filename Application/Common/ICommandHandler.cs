using MediatR;

namespace BrilliantSystem.Application.Common;

/// <summary>
/// Base contract for a command handler. Inherits <see cref="IRequestHandler{TRequest,TResponse}"/>
/// so MediatR discovers it through its regular assembly scanning while we
/// keep the command/query naming discipline enforced by the type system.
/// </summary>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>;
