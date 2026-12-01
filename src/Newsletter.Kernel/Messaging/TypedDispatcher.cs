using Microsoft.Extensions.DependencyInjection;
using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging;

internal sealed class TypedDispatcher<TRequest, TResult> : Dispatcher<TResult>
    where TRequest : IRequest<TResult>
{
    public override Task<Result<TResult>> DispatchAsync(IRequest<TResult> request, IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<IHandler<TRequest, TResult>>().HandleAsync((TRequest)request, cancellationToken);
}
