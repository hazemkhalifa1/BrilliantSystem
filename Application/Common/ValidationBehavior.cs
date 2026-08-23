using FluentValidation;
using MediatR;
using ValidationException = BrilliantSystem.Application.Common.Exceptions.ValidationException;

namespace BrilliantSystem.Application.Common;

/// <summary>
/// MediatR pipeline behavior that runs every registered FluentValidation
/// validator for the current request <em>before</em> the handler executes.
/// Registered as an open generic <c>IPipelineBehavior&lt;,&gt;</c>, so it is
/// applied to every command and query automatically.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        => _validators = validators;

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var failures = (await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(context, cancellationToken))))
                .SelectMany(result => result.Errors)
                .Where(failure => failure is not null)
                .Select(failure => failure.ErrorMessage)
                .ToList();

            if (failures.Count > 0)
            {
                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}
