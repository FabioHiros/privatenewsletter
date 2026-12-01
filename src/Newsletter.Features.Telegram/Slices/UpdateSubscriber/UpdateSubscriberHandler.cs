using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.UpdateSubscriber;

internal sealed class UpdateSubscriberHandler(IRepository<Subscriber> subscribers) : IHandler<UpdateSubscriberCommand, Unit>
{
    public async Task<Result<Unit>> HandleAsync(UpdateSubscriberCommand request, CancellationToken cancellationToken)
    {
        var subscriber = await subscribers.FindAsync(request.Id, cancellationToken);
        if (subscriber is null)
        {
            return Error.NotFound<Subscriber>(request.Id);
        }

        subscriber.Rename(request.Name);
        subscriber.ChangeTrust(request.IsTrusted);
        return Unit.Value;
    }
}
