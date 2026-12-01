using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.IsSubscribed;

internal sealed class IsSubscribedHandler(IRepository<Subscriber> subscribers) : IHandler<IsSubscribedQuery, bool>
{
    public async Task<Result<bool>> HandleAsync(IsSubscribedQuery request, CancellationToken cancellationToken) =>
        await subscribers.AnyAsync(new SubscriberWithChat(request.ChatId), cancellationToken);
}
