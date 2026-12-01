using System.Collections.Concurrent;
using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging;

internal sealed class Sender(IServiceProvider services) : ISender
{
    private static readonly ConcurrentDictionary<Type, object> Dispatchers = new();

    public Task<Result<TResult>> SendAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken)
    {
        var dispatcher = (Dispatcher<TResult>)Dispatchers.GetOrAdd(
            request.GetType(),
            requestType => Activator.CreateInstance(typeof(TypedDispatcher<,>).MakeGenericType(requestType, typeof(TResult)))!);

        return dispatcher.DispatchAsync(request, services, cancellationToken);
    }
}
