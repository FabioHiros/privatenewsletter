using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.FeatureName.Slices.SliceName;

internal sealed class SliceNameHandler : IHandler<SliceNameQuery, ResultType>
{
    public Task<Result<ResultType>> HandleAsync(SliceNameQuery request, CancellationToken cancellationToken) =>
        Task.FromResult<Result<ResultType>>(Error.Failure("SliceName.NotImplemented", "SliceName is scaffolded but not implemented yet."));
}
