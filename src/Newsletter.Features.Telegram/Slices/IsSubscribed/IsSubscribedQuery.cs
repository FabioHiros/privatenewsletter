using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Slices.IsSubscribed;

internal sealed record IsSubscribedQuery(long ChatId) : IQuery<bool>;
