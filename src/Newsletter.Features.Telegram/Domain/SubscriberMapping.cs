namespace Newsletter.Features.Telegram.Domain;

internal static class SubscriberMapping
{
    public static SubscriberDto ToDto(this Subscriber subscriber) => new(subscriber.Id, subscriber.ChatId, subscriber.Name, subscriber.IsTrusted);
}
