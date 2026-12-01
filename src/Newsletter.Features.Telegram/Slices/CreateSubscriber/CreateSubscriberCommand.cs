using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Slices.CreateSubscriber;

internal sealed record CreateSubscriberCommand(long ChatId, string Name) : ICommand<Guid>;
