using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.UpdateSubscriber;

internal sealed record UpdateSubscriberCommand(Guid Id, string Name, bool IsTrusted) : ICommand<Unit>;
