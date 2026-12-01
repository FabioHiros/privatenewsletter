using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Slices.UnsubscribeChat;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class UnsubscribeBotCommand(ISender sender) : IBotCommand
{
    public string Name => "unsubscribe";

    public string Description => "Stop getting digests in this chat";

    public ChatAccess RequiredAccess => ChatAccess.Subscriber;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var removed = await sender.SendAsync(new UnsubscribeChatCommand(request.ChatId), cancellationToken);
        return removed.IsSuccess ? "Unsubscribed. Send /subscribe any time to come back." : removed.Error.Message;
    }
}
