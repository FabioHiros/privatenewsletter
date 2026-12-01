using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Gateway;
using Newsletter.Features.Telegram.Storage;
using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Persistence;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.ListSubscribers;

internal sealed class ListSubscribersHandler(IRepository<Subscriber> subscribers, ITelegramGateway gateway)
    : IHandler<ListSubscribersQuery, SubscribersOverview>
{
    public async Task<Result<SubscribersOverview>> HandleAsync(ListSubscribersQuery request, CancellationToken cancellationToken)
    {
        var found = await subscribers.ListAsync(new SubscribersByName(), cancellationToken);
        return new SubscribersOverview(found.Select(subscriber => subscriber.ToDto()).ToList(), gateway.IsEnabled);
    }
}
