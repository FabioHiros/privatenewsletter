using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Features.Telegram.Formatting;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class StartBotCommand : IBotCommand
{
    public string Name => "start";

    public string Description => "Say hello and show your chat id";

    public ChatAccess RequiredAccess => ChatAccess.Stranger;

    public Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var name = DigestHtml.Encode(request.SenderName ?? "there");
        return Task.FromResult(
            $"Hi {name}! Send /subscribe to get every new digest here, or /latest to read the most recent one. Your chat id is <code>{request.ChatId}</code>.");
    }
}
