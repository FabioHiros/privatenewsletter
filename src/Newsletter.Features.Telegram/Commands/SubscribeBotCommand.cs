using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Slices.CreateSubscriber;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class SubscribeBotCommand(ISender sender) : IBotCommand
{
    public string Name => "subscribe";

    public string Description => "Get every new digest in this chat";

    public ChatAccess RequiredAccess => ChatAccess.Stranger;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var name = SubscriberRules.FitName(request.SenderName, request.ChatId);
        var created = await sender.SendAsync(new CreateSubscriberCommand(request.ChatId, name, IsTrusted: false), cancellationToken);
        return created.IsSuccess || created.Error.Code == "Subscriber.Duplicate"
            ? "You're subscribed. New digests will arrive here; send /unsubscribe to stop."
            : created.Error.Message;
    }
}
