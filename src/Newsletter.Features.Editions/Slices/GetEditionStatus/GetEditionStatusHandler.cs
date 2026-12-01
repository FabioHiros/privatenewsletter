using Newsletter.Features.Editions.Contracts;
using Newsletter.Features.Editions.Scheduling;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Editions.Slices.GetEditionStatus;

internal sealed class GetEditionStatusHandler(EditionStatus status, EditionTrigger trigger) : IHandler<GetEditionStatusQuery, EditionStatusDto>
{
    public Task<Result<EditionStatusDto>> HandleAsync(GetEditionStatusQuery request, CancellationToken cancellationToken) =>
        Task.FromResult<Result<EditionStatusDto>>(status.Snapshot(trigger.IsQueued));
}
