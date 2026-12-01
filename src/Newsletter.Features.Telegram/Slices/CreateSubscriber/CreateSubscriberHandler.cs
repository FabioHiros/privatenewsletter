using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.CreateSubscriber;

internal sealed class CreateSubscriberHandler(IRepository<Subscriber> subscribers, TimeProvider time) : IHandler<CreateSubscriberCommand, Guid>
{
    public async Task<Result<Guid>> HandleAsync(CreateSubscriberCommand request, CancellationToken cancellationToken)
    {
        if (await subscribers.AnyAsync(new SubscriberWithChat(request.ChatId), cancellationToken))
        {
            return Error.Conflict("Subscriber.Duplicate", $"Chat {request.ChatId} is already subscribed.");
        }

        var subscriber = Subscriber.Create(request.ChatId, request.Name, request.IsTrusted, time.GetUtcNow());
        subscribers.Add(subscriber);
        return subscriber.Id;
    }
}
