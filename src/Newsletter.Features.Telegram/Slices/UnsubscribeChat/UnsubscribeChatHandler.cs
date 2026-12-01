using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.UnsubscribeChat;

internal sealed class UnsubscribeChatHandler(IRepository<Subscriber> subscribers) : IHandler<UnsubscribeChatCommand, Unit>
{
    public async Task<Result<Unit>> HandleAsync(UnsubscribeChatCommand request, CancellationToken cancellationToken)
    {
        var subscriber = await subscribers.FirstOrDefaultAsync(new SubscriberWithChat(request.ChatId, forUpdate: true), cancellationToken);
        if (subscriber is null)
        {
            return Error.NotFound("Subscriber.NotSubscribed", "This chat is not subscribed.");
        }

        subscribers.Remove(subscriber);
        return Unit.Value;
    }
}
