using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Tests.Pipeline;

internal sealed class PingQueryHandler : IHandler<PingQuery, int>
{
    public Task<Result<int>> HandleAsync(PingQuery request, CancellationToken cancellationToken) =>
        Task.FromResult<Result<int>>(42);
}
