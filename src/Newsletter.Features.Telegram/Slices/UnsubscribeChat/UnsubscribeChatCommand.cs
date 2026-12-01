using Newsletter.Kernel.Messaging;
using Newsletter.Kernel.Results;

namespace Newsletter.Features.Telegram.Slices.UnsubscribeChat;

internal sealed record UnsubscribeChatCommand(long ChatId) : ICommand<Unit>;
