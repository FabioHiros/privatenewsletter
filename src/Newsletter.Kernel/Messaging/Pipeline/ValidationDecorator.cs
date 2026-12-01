using FluentValidation;
using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging.Pipeline;

internal sealed class ValidationDecorator<TRequest, TResult>(
    IHandler<TRequest, TResult> inner,
    IEnumerable<IValidator<TRequest>> validators)
    : IHandler<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    public async Task<Result<TResult>> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        var failures = new List<string>();
        foreach (var validator in validators)
        {
            var outcome = await validator.ValidateAsync(request, cancellationToken);
            failures.AddRange(outcome.Errors.Select(error => error.ErrorMessage));
        }

        if (failures.Count > 0)
        {
            return Error.Validation($"{typeof(TRequest).Name}.Invalid", string.Join(" ", failures));
        }

        return await inner.HandleAsync(request, cancellationToken);
    }
}
