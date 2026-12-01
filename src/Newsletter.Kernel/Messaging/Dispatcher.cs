using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging;

internal abstract class Dispatcher<TResult>
{
    public abstract Task<Result<TResult>> DispatchAsync(IRequest<TResult> request, IServiceProvider services, CancellationToken cancellationToken);
}
