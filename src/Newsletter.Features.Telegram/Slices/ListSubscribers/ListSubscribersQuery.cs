using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Slices.ListSubscribers;

internal sealed record ListSubscribersQuery : IQuery<SubscribersOverview>;
