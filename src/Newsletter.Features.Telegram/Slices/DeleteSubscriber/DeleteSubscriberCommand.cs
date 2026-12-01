using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.DeleteSubscriber;

internal sealed record DeleteSubscriberCommand(Guid Id) : ICommand<Unit>;
