using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Persistence;

namespace Newsletter.Features.Telegram.Storage;

internal sealed class SubscriberWithChat : Specification<Subscriber>
{
    public SubscriberWithChat(long chatId) => Where(subscriber => subscriber.ChatId == chatId);
}
