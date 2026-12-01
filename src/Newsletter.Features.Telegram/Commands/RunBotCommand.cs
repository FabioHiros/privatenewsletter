using Newsletter.Features.Editions.Contracts;
using Newsletter.Features.Telegram.Bot;
using Newsletter.Features.Telegram.Domain;
using Newsletter.Kernel.Messaging;

namespace Newsletter.Features.Telegram.Commands;

internal sealed class RunBotCommand(ISender sender) : IBotCommand
{
    public string Name => "run";

    public string Description => "Fetch the news and publish a new digest now";

    public ChatAccess RequiredAccess => ChatAccess.Trusted;

    public async Task<string> ExecuteAsync(BotRequest request, CancellationToken cancellationToken)
    {
        var queued = await sender.SendAsync(new RequestEditionCommand(), cancellationToken);
        return queued.IsSuccess
            ? "Edition queued. The digest arrives here when it is ready."
            : queued.Error.Message;
    }
}
