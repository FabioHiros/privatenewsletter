using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.DeleteSubscriber;

internal sealed class DeleteSubscriberHandler(IRepository<Subscriber> subscribers) : IHandler<DeleteSubscriberCommand, Unit>
{
    public async Task<Result<Unit>> HandleAsync(DeleteSubscriberCommand request, CancellationToken cancellationToken)
    {
        var subscriber = await subscribers.FindAsync(request.Id, cancellationToken);
        if (subscriber is null)
        {
            return Error.NotFound<Subscriber>(request.Id);
        }

        subscribers.Remove(subscriber);
        return Unit.Value;
    }
}
