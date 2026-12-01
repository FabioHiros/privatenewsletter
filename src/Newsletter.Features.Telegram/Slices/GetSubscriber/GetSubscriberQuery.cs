using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Slices.GetSubscriber;

internal sealed record GetSubscriberQuery(Guid Id) : IQuery<SubscriberDto>;
