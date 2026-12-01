using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Telegram.Storage;

internal sealed class SubscribersByName : Specification<Subscriber>
{
    public SubscribersByName() => OrderBy(subscriber => subscriber.Name);
}
