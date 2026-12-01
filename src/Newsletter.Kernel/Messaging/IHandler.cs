using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging;

public interface IHandler<in TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    Task<Result<TResult>> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
