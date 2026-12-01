using Newsletter.Kernel.Results;

namespace Newsletter.Kernel.Messaging;

public interface ISender
{
    Task<Result<TResult>> SendAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken);
}
