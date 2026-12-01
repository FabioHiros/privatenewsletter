using Newsletter.Features.Editions.Contracts;
using Newsletter.Features.Editions.Scheduling;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Editions.Slices.RequestEdition;

internal sealed class RequestEditionHandler(EditionTrigger trigger) : IHandler<RequestEditionCommand, Unit>
{
    public Task<Result<Unit>> HandleAsync(RequestEditionCommand request, CancellationToken cancellationToken)
    {
        trigger.Request();
        return Task.FromResult<Result<Unit>>(Unit.Value);
    }
}
