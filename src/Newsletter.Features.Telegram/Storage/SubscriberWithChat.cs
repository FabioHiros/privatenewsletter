using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Telegram.Storage;

internal sealed class SubscriberWithChat : Specification<Subscriber>
{
    public SubscriberWithChat(long chatId, bool forUpdate = false)
    {
        Where(subscriber => subscriber.ChatId == chatId);
        if (forUpdate)
        {
            ForUpdate();
        }
    }
}
