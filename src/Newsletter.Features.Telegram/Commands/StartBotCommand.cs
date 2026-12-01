using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Formatting;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class StartBotCommand : IBotCommand
{
    public string Name => "start";

    public string Description => "Say hello and show your chat id";

    public bool AllowsStrangers => true;

    public Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var name = DigestHtml.Encode(request.SenderName ?? "there");
        return Task.FromResult($"Hi {name}! Your chat id is <code>{request.ChatId}</code>. Send /help to see what I can do.");
    }
}
