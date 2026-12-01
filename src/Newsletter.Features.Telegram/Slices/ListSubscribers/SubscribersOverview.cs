using Newsletter.Features.Telegram.Domain;

namespace Newsletter.Features.Telegram.Slices.ListSubscribers;

internal sealed record SubscribersOverview(IReadOnlyList<SubscriberDto> Subscribers, bool BotEnabled);
