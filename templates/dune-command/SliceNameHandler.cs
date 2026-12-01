using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.FeatureName.Slices.SliceName;

internal sealed class SliceNameHandler : IHandler<SliceNameCommand, ResultType>
{
    public Task<Result<ResultType>> HandleAsync(SliceNameCommand request, CancellationToken cancellationToken) =>
        Task.FromResult<Result<ResultType>>(Error.Failure("SliceName.NotImplemented", "SliceName is scaffolded but not implemented yet."));
}
